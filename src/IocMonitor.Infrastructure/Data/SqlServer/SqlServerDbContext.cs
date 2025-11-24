using IocMonitor.Domain.Entities;
using IocMonitor.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace IocMonitor.Infrastructure.Data.SqlServer;

public class SqlServerDbContext : DbContext
{
    public SqlServerDbContext(DbContextOptions<SqlServerDbContext> options) : base(options)
    {
    }

    public DbSet<DeviceEntity> Devices { get; set; }
    public DbSet<AlertEntity> Alerts { get; set; }
    public DbSet<RuleEntity> Rules { get; set; }
    public DbSet<HistoricalAggregateEntity> HistoricalAggregates { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new DeviceConfiguration());
        modelBuilder.ApplyConfiguration(new AlertConfiguration());  
        modelBuilder.ApplyConfiguration(new RuleConfiguration());
        modelBuilder.ApplyConfiguration(new HistoricalAggregateConfiguration());
    }
}