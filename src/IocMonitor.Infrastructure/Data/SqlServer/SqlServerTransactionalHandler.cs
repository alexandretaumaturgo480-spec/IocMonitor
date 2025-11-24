using IocMonitor.Domain.Base.Data;
using IocMonitor.Domain.Base.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace IocMonitor.Infrastructure.Data.SqlServer;

public class SqlServerTransactionalHandler : ITransactionalHandler
{
    private readonly SqlServerDbContext _context;
    private readonly ILogger<SqlServerTransactionalHandler> _logger;

    public SqlServerTransactionalHandler(SqlServerDbContext context, ILogger<SqlServerTransactionalHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<T>> ToListAsync<T>(ISpecification<T> specification, CancellationToken cancellationToken = default) where T : Entity
    {
        _logger.LogDebug("Executing ToListAsync for {EntityType} in SQL Server", typeof(T).Name);
        
        var queryable = _context.Set<T>().AsQueryable();
        var expression = specification.ToExpression();
        
        return await queryable.Where(expression).ToListAsync(cancellationToken);
    }

    public async Task<T?> FirstOrDefaultAsync<T>(ISpecification<T> specification, CancellationToken cancellationToken = default) where T : Entity
    {
        _logger.LogDebug("Executing FirstOrDefaultAsync for {EntityType} in SQL Server", typeof(T).Name);
        
        var queryable = _context.Set<T>().AsQueryable();
        var expression = specification.ToExpression();
        
        return await queryable.Where(expression).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync<T>(T entity, CancellationToken cancellationToken = default) where T : Entity
    {
        _logger.LogDebug("Adding entity of type {EntityType} to SQL Server", typeof(T).Name);
        
        await _context.Set<T>().AddAsync(entity, cancellationToken);
    }

    public async Task UpdateAsync<T>(T entity, CancellationToken cancellationToken = default) where T : Entity
    {
        _logger.LogDebug("Updating entity of type {EntityType} in SQL Server", typeof(T).Name);
        
        _context.Set<T>().Update(entity);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Saving changes to SQL Server database");
        
        await _context.SaveChangesAsync(cancellationToken);
    }
}