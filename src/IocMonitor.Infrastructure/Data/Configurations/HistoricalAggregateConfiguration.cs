using IocMonitor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IocMonitor.Infrastructure.Data.Configurations;

public class HistoricalAggregateConfiguration : IEntityTypeConfiguration<HistoricalAggregateEntity>
{
    public void Configure(EntityTypeBuilder<HistoricalAggregateEntity> builder)
    {
        builder.ToTable("HistoricalAggregates");
        
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd();
            
        builder.Property(e => e.DeviceId)
            .IsRequired();
            
        builder.Property(e => e.Metric)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(e => e.Bucket)
            .IsRequired();
            
        builder.Property(e => e.Aggregate)
            .IsRequired();
            
        builder.Property(e => e.Min)
            .IsRequired();
            
        builder.Property(e => e.Max)
            .IsRequired();
            
        builder.Property(e => e.Avg)
            .IsRequired();
            
        builder.Property(e => e.Count)
            .IsRequired();
            
        builder.Property(e => e.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(e => e.UpdatedAt);
        
        builder.HasIndex(e => e.DeviceId);
        builder.HasIndex(e => new { e.DeviceId, e.Metric, e.Bucket });
        builder.HasIndex(e => e.Bucket);
    }
}
