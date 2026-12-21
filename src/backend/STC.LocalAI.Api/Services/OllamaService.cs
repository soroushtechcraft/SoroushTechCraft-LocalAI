using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
namespace STC.LocalAI.Api.Services;
public sealed class OllamaService(HttpClient http) {
 private static readonly JsonSerializerOptions JsonOptions=new(JsonSerializerDefaults.Web);
 public async Task<object> GetStatusAsync(CancellationToken ct) {
  try { using var r=await http.GetAsync("",ct); return new {connected=r.IsSuccessStatusCode,endpoint=http.BaseAddress?.ToString()}; }
  catch(HttpRequestException) { return new {connected=false,endpoint=http.BaseAddress?.ToString()}; }
 }
 public async Task<JsonElement> ListModelsAsync(CancellationToken ct) {
  using var r=await http.GetAsync("api/tags",ct); r.EnsureSuccessStatusCode();
  using var d=await JsonDocument.ParseAsync(await r.Content.ReadAsStreamAsync(ct),cancellationToken:ct); return d.RootElement.Clone();
 }
 public async Task DeleteModelAsync(string name,CancellationToken ct) {
  using var request=new HttpRequestMessage(HttpMethod.Delete,"api/delete") {
   Content=JsonContent.Create(new {name})
  };
  using var response=await http.SendAsync(request,ct);
  response.EnsureSuccessStatusCode();
 }
 public async Task<JsonElement> PullModelAsync(string name,CancellationToken ct) {
  using var r=await http.PostAsJsonAsync("api/pull",new {name,stream=false},ct); r.EnsureSuccessStatusCode();
  using var d=await JsonDocument.ParseAsync(await r.Content.ReadAsStreamAsync(ct),cancellationToken:ct); return d.RootElement.Clone();
 }
 public async IAsyncEnumerable<string> ChatStreamAsync(string model,IReadOnlyList<OllamaMessage> messages,[EnumeratorCancellation] CancellationToken ct) {
  var body=JsonSerializer.Serialize(new {model,messages,stream=true},JsonOptions);
  using var req=new HttpRequestMessage(HttpMethod.Post,"api/chat"){Content=new StringContent(body,Encoding.UTF8,"application/json")};
  using var res=await http.SendAsync(req,HttpCompletionOption.ResponseHeadersRead,ct); res.EnsureSuccessStatusCode();
  await using var stream=await res.Content.ReadAsStreamAsync(ct); using var reader=new StreamReader(stream);
  while(!reader.EndOfStream&&!ct.IsCancellationRequested) {
   var line=await reader.ReadLineAsync(ct); if(string.IsNullOrWhiteSpace(line)) continue;
   using var d=JsonDocument.Parse(line); var root=d.RootElement;
   if(root.TryGetProperty("error",out var error)) throw new InvalidOperationException(error.GetString()??"Ollama error.");
   if(root.TryGetProperty("message",out var msg)&&msg.TryGetProperty("content",out var content)) { var token=content.GetString(); if(!string.IsNullOrEmpty(token)) yield return token; }
   if(root.TryGetProperty("done",out var done)&&done.GetBoolean()) yield break;
  }
 }
}
public sealed record OllamaMessage(string Role,string Content);