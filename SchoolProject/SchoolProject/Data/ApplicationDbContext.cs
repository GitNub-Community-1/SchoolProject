

using System.Text.Json;
using FinanceHelper.Models.Entities;
using Microsoft.EntityFrameworkCore;
using SchoolProject.Models.Entities;

namespace SchoolProject.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Твои существующие DbSet
    public DbSet<User> Users { get; set; }
    public DbSet<Question> Questions { get; set; }
    
    // Новые DbSet
    public DbSet<ChatSession> ChatSessions { get; set; }
    public DbSet<ChatMessage> ChatMessages { get; set; }
    public DbSet<DocumentChunk> DocumentChunks { get; set; }
    public DbSet<DocumentInfo> DocumentInfos { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<News> News { get; set; }
    public DbSet<NewsCategory> NewsCategories { get; set; }
    public DbSet<Announcement> Announcements { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<EventType> EventTypes { get; set; }
    public DbSet<EventParticipant> EventParticipants { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Настройка для хранения float[] как JSON
        modelBuilder.Entity<DocumentChunk>()
            .Property(e => e.Embedding)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<float[]>(v, (JsonSerializerOptions?)null) ?? Array.Empty<float>());
        // Настройка для Event
        modelBuilder.Entity<Event>()
            .HasOne(e => e.EventType)
            .WithMany(t => t.Events)
            .HasForeignKey(e => e.EventTypeId);
        
        modelBuilder.Entity<Event>()
            .HasOne(e => e.Creator)
            .WithMany()
            .HasForeignKey(e => e.CreatorId);
        
        // Настройка для EventParticipant
        modelBuilder.Entity<EventParticipant>()
            .HasOne(p => p.Event)
            .WithMany(e => e.Participants)
            .HasForeignKey(p => p.EventId);
        
        modelBuilder.Entity<EventParticipant>()
            .HasOne(p => p.User)
            .WithMany()
            .HasForeignKey(p => p.UserId);
        
        // Уникальность регистрации (один пользователь - одно мероприятие)
        modelBuilder.Entity<EventParticipant>()
            .HasIndex(p => new { p.EventId, p.UserId })
            .IsUnique();
        
        // Настройка для хранения JSON полей
        modelBuilder.Entity<Event>()
            .Property(e => e.Gallery)
            .HasConversion(
                v => v,
                v => v);
        
        modelBuilder.Entity<Event>()
            .Property(e => e.TargetGroups)
            .HasConversion(
                v => v,
                v => v);
        
        modelBuilder.Entity<Event>()
            .Property(e => e.Tags)
            .HasConversion(
                v => v,
                v => v);
    }
}