using IocMonitor.Domain.Base.Data;
using IocMonitor.Domain.Base.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace IocMonitor.Infrastructure.Data.SqlServer;

public class SqlServerDbContextHandler : IDbContextHandler
{
    private readonly SqlServerDbContext _context;
    private readonly ILogger<SqlServerDbContextHandler> _logger;

    public SqlServerDbContextHandler(SqlServerDbContext context, ILogger<SqlServerDbContextHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<T>> ToListAsync<T>(ISpecification<T> specification, CancellationToken cancellationToken = default) where T : Entity
    {
        _logger.LogDebug("Executing ToListAsync for {EntityType}", typeof(T).Name);

        var dbSet = _context.Set<T>();
        var query = dbSet.Where(specification.ToExpression());

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<T?> FirstOrDefaultAsync<T>(ISpecification<T> specification, CancellationToken cancellationToken = default) where T : Entity
    {
        _logger.LogDebug("Executing FirstOrDefaultAsync for {EntityType}", typeof(T).Name);

        var dbSet = _context.Set<T>();
        var query = dbSet.Where(specification.ToExpression());

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync<T>(T entity, CancellationToken cancellationToken = default) where T : Entity
    {
        _logger.LogDebug("Adding entity of type {EntityType}", typeof(T).Name);

        await _context.Set<T>().AddAsync(entity, cancellationToken);
    }

    public async Task UpdateAsync<T>(T entity, CancellationToken cancellationToken = default) where T : Entity
    {
        _logger.LogDebug("Updating entity of type {EntityType}", typeof(T).Name);

        _context.Set<T>().Update(entity);
        await Task.CompletedTask;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);
}