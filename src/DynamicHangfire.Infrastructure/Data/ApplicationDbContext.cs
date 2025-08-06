using DynamicHangfire.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DynamicHangfire.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<JobEntity> Jobs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<JobEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Type).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Parameters).HasColumnType("LONGTEXT");
            entity.Property(e => e.Result).HasColumnType("LONGTEXT");
            entity.Property(e => e.ErrorMessage).HasColumnType("LONGTEXT");
            entity.Property(e => e.CronExpression).HasMaxLength(100);
            entity.Property(e => e.Status).HasConversion<string>().HasColumnType("VARCHAR(50)");
        });

        base.OnModelCreating(modelBuilder);
    }
}
