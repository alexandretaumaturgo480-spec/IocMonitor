using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IocMonitor.Domain.Entities;

namespace IocMonitor.Infrastructure.Data.Configurations;

public class DeviceConfiguration : IEntityTypeConfiguration<DeviceEntity>
{
    public void Configure(EntityTypeBuilder<DeviceEntity> builder)
    {
        builder.ToTable("Devices");
        
        builder.HasKey(d => d.DeviceId);
        
        builder.Property(d => d.DeviceId)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(d => d.Description)
            .HasMaxLength(1000);
            
        builder.Property(d => d.Location)
            .HasMaxLength(500);
            
        builder.Property(d => d.DeviceType)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(d => d.Manufacturer)
            .HasMaxLength(200);
            
        builder.Property(d => d.Model)
            .HasMaxLength(200);
            
        builder.Property(d => d.SerialNumber)
            .HasMaxLength(100);
            
        builder.Property(d => d.Properties)
            .HasConversion(
                v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null),
                v => System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(v, (System.Text.Json.JsonSerializerOptions?)null) ?? new Dictionary<string, string>()
            )
            .HasColumnType("nvarchar(max)");
            
        builder.Property(d => d.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);
            
        builder.Property(d => d.StatusReason)
            .HasMaxLength(500);
            
        builder.Property(d => d.LastSeen)
            .IsRequired();
            
        builder.Property(d => d.LastStatusChange)
            .IsRequired();
            
        builder.Property(d => d.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(d => d.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.HasIndex(d => d.DeviceType);
        builder.HasIndex(d => d.Status);
        builder.HasIndex(d => d.Location);
        builder.HasIndex(d => d.LastSeen);
        builder.HasIndex(d => d.Manufacturer);
        builder.HasIndex(d => new { d.DeviceType, d.Status });
    }
}