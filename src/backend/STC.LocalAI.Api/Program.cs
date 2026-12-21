using Microsoft.EntityFrameworkCore;
using STC.LocalAI.Api.Data;
using STC.LocalAI.Api.Services;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5080");

var ollamaUrl = builder.Configuration["Ollama:BaseUrl"] ?? "http://127.0.0.1:11434";
var dbPath = builder.Configuration["Database:Path"] ?? "data/stc-localai.db";
Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(dbPath))!);

builder.Services.AddDbContext<LocalAiDbContext>(o => o.UseSqlite($"Data Source={dbPath}"));
builder.Services.AddHttpClient<OllamaService>(client =>
{
    client.BaseAddress = new Uri(ollamaUrl.TrimEnd('/') + "/");
    client.Timeout = Timeout.InfiniteTimeSpan;
});
builder.Services.AddCors(options => options.AddPolicy("LocalUI", policy =>
    policy.WithOrigins("http://localhost:4200", "http://127.0.0.1:4200")
          .AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseCors("LocalUI");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LocalAiDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.MapGet("/api/health", async (OllamaService ollama, CancellationToken ct) =>
    Results.Ok(new { status = "ok", runtime = await ollama.GetStatusAsync(ct) }));

app.MapGet("/api/models", async (OllamaService ollama, CancellationToken ct) =>
{
    try { return (IResult)Results.Ok(await ollama.ListModelsAsync(ct)); }
    catch (HttpRequestException ex) { return Results.Problem(ex.Message, statusCode: 503, title: "Ollama unavailable"); }
});

app.MapPost("/api/models/pull", async (PullRequest request, OllamaService ollama, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(request.Name))
        return (IResult)Results.BadRequest(new { error = "Model name is required." });
    try { return (IResult)Results.Ok(await ollama.PullModelAsync(request.Name.Trim(), ct)); }
    catch (HttpRequestException ex) { return Results.Problem(ex.Message, statusCode: 503, title: "Model pull failed"); }
});

app.MapDelete("/api/models", async (DeleteModelRequest request, OllamaService ollama, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(request.Name))
        return (IResult)Results.BadRequest(new { error = "Model name is required." });
    try { await ollama.DeleteModelAsync(request.Name.Trim(), ct); return Results.NoContent(); }
    catch (HttpRequestException ex) { return Results.Problem(ex.Message, statusCode: 503, title: "Ollama model deletion failed"); }
});

app.MapGet("/api/conversations", async (LocalAiDbContext db, CancellationToken ct) =>
{
    var items = await db.Conversations.ToListAsync(ct);
    return Results.Ok(items.OrderByDescending(x => x.UpdatedAt));
});

app.MapGet("/api/conversations/{id:guid}", async (Guid id, LocalAiDbContext db, CancellationToken ct) =>
{
    var item = await db.Conversations.Include(x => x.Messages).FirstOrDefaultAsync(x => x.Id == id, ct);
    if (item is null) return (IResult)Results.NotFound();
    return Results.Ok(item);
});

app.MapDelete("/api/conversations/{id:guid}", async (Guid id, LocalAiDbContext db, CancellationToken ct) =>
{
    var item = await db.Conversations.FindAsync(new object[] { id }, ct);
    if (item is null) return (IResult)Results.NotFound();
    db.Conversations.Remove(item);
    await db.SaveChangesAsync(ct);
    return Results.NoContent();
});

app.MapPost("/api/chat", async (ChatRequest request, LocalAiDbContext db, OllamaService ollama, HttpContext context, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(request.Model) || string.IsNullOrWhiteSpace(request.Message))
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new { error = "Model and message are required." }, ct);
        return;
    }

    var conversation = request.ConversationId is Guid id
        ? await db.Conversations.Include(x => x.Messages).FirstOrDefaultAsync(x => x.Id == id, ct)
        : null;
    if (conversation is null)
    {
        conversation = new Conversation { Title = request.Message[..Math.Min(60, request.Message.Length)] };
        db.Conversations.Add(conversation);
    }

    conversation.Messages.Add(new ChatMessage { Role = "user", Content = request.Message });
    conversation.UpdatedAt = DateTimeOffset.UtcNow;
    await db.SaveChangesAsync(ct);

    context.Response.ContentType = "text/event-stream";
    context.Response.Headers.CacheControl = "no-cache";
    var answer = new System.Text.StringBuilder();

    try
    {
        var history = conversation.Messages.OrderBy(m => m.CreatedAt)
            .Select(m => new OllamaMessage(m.Role, m.Content)).ToList();

        await foreach (var token in ollama.ChatStreamAsync(request.Model, history, ct))
        {
            answer.Append(token);
            var payload = System.Text.Json.JsonSerializer.Serialize(new { token, conversationId = conversation.Id });
            await context.Response.WriteAsync($"data: {payload}\n\n", ct);
            await context.Response.Body.FlushAsync(ct);
        }

        conversation.Messages.Add(new ChatMessage { Role = "assistant", Content = answer.ToString() });
        conversation.UpdatedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);
        await context.Response.WriteAsync("data: [DONE]\n\n", ct);
        await context.Response.Body.FlushAsync(ct);
    }
    catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
    catch (Exception ex)
    {
        var error = System.Text.Json.JsonSerializer.Serialize(new { error = ex.Message });
        await context.Response.WriteAsync($"event: error\ndata: {error}\n\n", CancellationToken.None);
    }
});

app.Run();

public sealed record PullRequest(string Name);\npublic sealed record DeleteModelRequest(string Name);
public sealed record ChatRequest(string Model, string Message, Guid? ConversationId = null);
