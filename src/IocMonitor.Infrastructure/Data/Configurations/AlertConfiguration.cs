using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IocMonitor.Domain.Entities;

namespace IocMonitor.Infrastructure.Data.Configurations;

public class AlertConfiguration : IEntityTypeConfiguration<AlertEntity>
{
    public void Configure(EntityTypeBuilder<AlertEntity> builder)
    {
        builder.ToTable("Alerts");
        
        builder.HasKey(a => a.Id);
        
        builder.Property(a => a.Id)
            .ValueGeneratedOnAdd();
            
        builder.Property(a => a.DeviceId)
            .IsRequired();
            
        builder.Property(a => a.RuleId)
            .IsRequired(); 
            
        builder.Property(a => a.Severity)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);
              
            
        builder.Property(a => a.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(a => a.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.HasOne(a => a.Device)
            .WithMany()
            .HasForeignKey(a => a.DeviceId)
            .HasPrincipalKey(d => d.DeviceId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne<RuleEntity>()
            .WithMany()
            .HasForeignKey(a => a.RuleId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasIndex(a => a.DeviceId);
        builder.HasIndex(a => a.RuleId); 
        builder.HasIndex(a => a.Severity); 
        builder.HasIndex(a => a.CreatedAt); 
    }
}