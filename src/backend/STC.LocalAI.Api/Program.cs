using Microsoft.EntityFrameworkCore;
using STC.LocalAI.Api.Data;
using STC.LocalAI.Api.Services;
var builder=WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5080");
var ollamaUrl=builder.Configuration["Ollama:BaseUrl"]??"http://127.0.0.1:11434";
var dbPath=builder.Configuration["Database:Path"]??"data/stc-localai.db";
Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(dbPath))!);
builder.Services.AddDbContext<LocalAiDbContext>(o=>o.UseSqlite($"Data Source={dbPath}"));
builder.Services.AddHttpClient<OllamaService>(c=>{c.BaseAddress=new Uri(ollamaUrl.TrimEnd('/')+"/");c.Timeout=Timeout.InfiniteTimeSpan;});
builder.Services.AddCors(o=>o.AddPolicy("LocalUI",p=>p.WithOrigins("http://localhost:4200","http://127.0.0.1:4200").AllowAnyHeader().AllowAnyMethod()));
var app=builder.Build(); app.UseCors("LocalUI");
using(var scope=app.Services.CreateScope()){var db=scope.ServiceProvider.GetRequiredService<LocalAiDbContext>();await db.Database.EnsureCreatedAsync();}
app.MapGet("/api/health",async(OllamaService o,CancellationToken ct)=>Results.Ok(new{status="ok",runtime=await o.GetStatusAsync(ct)}));
app.MapGet("/api/models",async(OllamaService o,CancellationToken ct)=>{try{return Results.Ok(await o.ListModelsAsync(ct));}catch(HttpRequestException e){return Results.Problem(e.Message,statusCode:503,title:"Ollama unavailable");}});
app.MapPost("/api/models/pull",async(PullRequest r,OllamaService o,CancellationToken ct)=>{if(string.IsNullOrWhiteSpace(r.Name))return Results.BadRequest(new{error="Model name is required."});try{return Results.Ok(await o.PullModelAsync(r.Name.Trim(),ct));}catch(HttpRequestException e){return Results.Problem(e.Message,statusCode:503,title:"Model pull failed");}});
app.MapGet("/api/conversations",async(LocalAiDbContext db,CancellationToken ct)=>{var items=await db.Conversations.ToListAsync(ct);return Results.Ok(items.OrderByDescending(x=>x.UpdatedAt));});
app.MapGet("/api/conversations/{id:guid}",async(Guid id,LocalAiDbContext db,CancellationToken ct)=>{var item=await db.Conversations.Include(x=>x.Messages).FirstOrDefaultAsync(x=>x.Id==id,ct);if(item is null)return (IResult)Results.NotFound();return Results.Ok(item);});
app.MapPost("/api/chat",async(ChatRequest r,LocalAiDbContext db,OllamaService ollama,HttpContext ctx,CancellationToken ct)=>{
 if(string.IsNullOrWhiteSpace(r.Model)||string.IsNullOrWhiteSpace(r.Message))return Results.BadRequest(new{error="Model and message are required."});
 var c=r.ConversationId is Guid id?await db.Conversations.Include(x=>x.Messages).FirstOrDefaultAsync(x=>x.Id==id,ct):null;
 if(c is null){c=new Conversation{Title=r.Message[..Math.Min(60,r.Message.Length)]};db.Conversations.Add(c);}
 c.Messages.Add(new ChatMessage{Role="user",Content=r.Message});c.UpdatedAt=DateTimeOffset.UtcNow;await db.SaveChangesAsync(ct);
 ctx.Response.ContentType="text/event-stream";ctx.Response.Headers.CacheControl="no-cache";var answer=new System.Text.StringBuilder();
 try{
  var history=c.Messages.OrderBy(m=>m.CreatedAt).Select(m=>new OllamaMessage(m.Role,m.Content)).ToList();
  await foreach(var token in ollama.ChatStreamAsync(r.Model,history,ct)){answer.Append(token);var payload=System.Text.Json.JsonSerializer.Serialize(new{token,conversationId=c.Id});await ctx.Response.WriteAsync($"data: {payload}\n\n",ct);await ctx.Response.Body.FlushAsync(ct);}
  c.Messages.Add(new ChatMessage{Role="assistant",Content=answer.ToString()});c.UpdatedAt=DateTimeOffset.UtcNow;await db.SaveChangesAsync(ct);await ctx.Response.WriteAsync("data: [DONE]\n\n",ct);
 }catch(OperationCanceledException) when(ct.IsCancellationRequested){}catch(Exception e){var error=System.Text.Json.JsonSerializer.Serialize(new{error=e.Message});await ctx.Response.WriteAsync($"event: error\ndata: {error}\n\n",CancellationToken.None);}
});
app.Run();
public sealed record PullRequest(string Name);
public sealed record ChatRequest(string Model,string Message,Guid? ConversationId=null);