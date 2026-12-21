using Microsoft.EntityFrameworkCore;
namespace STC.LocalAI.Api.Data;
public sealed class LocalAiDbContext(DbContextOptions<LocalAiDbContext> options) : DbContext(options)
{
 public DbSet<Conversation> Conversations => Set<Conversation>();
 public DbSet<ChatMessage> Messages => Set<ChatMessage>();
 protected override void OnModelCreating(ModelBuilder b) {
  b.Entity<Conversation>().HasMany(x=>x.Messages).WithOne(x=>x.Conversation).HasForeignKey(x=>x.ConversationId).OnDelete(DeleteBehavior.Cascade);
  b.Entity<Conversation>().HasIndex(x=>x.UpdatedAt);
 }
}
public sealed class Conversation {
 public Guid Id {get;set;}=Guid.NewGuid();
 public string Title {get;set;}="New conversation";
 public DateTimeOffset CreatedAt {get;set;}=DateTimeOffset.UtcNow;
 public DateTimeOffset UpdatedAt {get;set;}=DateTimeOffset.UtcNow;
 public List<ChatMessage> Messages {get;set;}=[];
}
public sealed class ChatMessage {
 public Guid Id {get;set;}=Guid.NewGuid();
 public Guid ConversationId {get;set;}
 public string Role {get;set;}="user";
 public string Content {get;set;}="";
 public DateTimeOffset CreatedAt {get;set;}=DateTimeOffset.UtcNow;
 public Conversation? Conversation {get;set;}
}