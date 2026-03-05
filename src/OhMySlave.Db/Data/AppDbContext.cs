using Microsoft.EntityFrameworkCore;
using OhMySlave.Core.Entities;

namespace OhMySlave.Db.Data;

/// <summary>
/// 应用程序数据库上下文
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<AgentTeam> AgentTeams { get; set; } = null!;
    public DbSet<Agent> Agents { get; set; } = null!;
    public DbSet<AgentTask> Tasks { get; set; } = null!;
    public DbSet<Badge> Badges { get; set; } = null!;
    public DbSet<Metric> Metrics { get; set; } = null!;
    public DbSet<Log> Logs { get; set; } = null!;
    public DbSet<LlmProvider> LlmProviders { get; set; } = null!;
    public DbSet<TeamTemplate> TeamTemplates { get; set; } = null!;
    public DbSet<Memory> Memories { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User 配置
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.HasIndex(e => e.Username).IsUnique();
        });

        // AgentTeam 配置
        modelBuilder.Entity<AgentTeam>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);
            entity.Property(e => e.WorkflowType).HasConversion<string>().HasMaxLength(50);
            entity.HasMany(e => e.Agents)
                .WithOne(a => a.Team)
                .HasForeignKey(a => a.TeamId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Agent 配置
        modelBuilder.Entity<Agent>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Role).IsRequired().HasMaxLength(500);
            entity.Property(e => e.ModelName).IsRequired().HasMaxLength(100);
            entity.HasOne(e => e.LlmProvider)
                .WithMany(p => p.Agents)
                .HasForeignKey(e => e.LlmProviderId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // AgentTask 配置
        modelBuilder.Entity<AgentTask>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.CreatedAt);
        });

        // Badge 配置
        modelBuilder.Entity<Badge>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.BadgeType).IsRequired().HasMaxLength(100);
        });

        // Metric 配置
        modelBuilder.Entity<Metric>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MetricType).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.RecordedAt);
        });

        // Log 配置
        modelBuilder.Entity<Log>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Level).HasConversion<string>().HasMaxLength(50);
            entity.Property(e => e.Message).IsRequired();
            entity.HasIndex(e => e.Timestamp);
        });

        // LlmProvider 配置
        modelBuilder.Entity<LlmProvider>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ProviderType).HasConversion<string>().HasMaxLength(50);
            entity.HasIndex(e => e.IsEnabled);
            entity.HasIndex(e => e.Priority);
        });

        // TeamTemplate 配置
        modelBuilder.Entity<TeamTemplate>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Category).HasMaxLength(100);
        });

        // Memory 配置
        modelBuilder.Entity<Memory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.AgentId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Type).HasMaxLength(50);
            entity.HasIndex(e => e.AgentId);
            entity.HasIndex(e => e.CreatedAt);
        });
    }
}
