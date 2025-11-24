using IocMonitor.Domain.Base.Domain;

namespace IocMonitor.Domain.Base.Data;
 
public interface IQueryHandler
{
    Task<List<T>> ToListAsync<T>(ISpecification<T> specification, CancellationToken cancellationToken = default) where T : Entity;
    Task<T?> FirstOrDefaultAsync<T>(ISpecification<T> specification, CancellationToken cancellationToken = default) where T : Entity;
}