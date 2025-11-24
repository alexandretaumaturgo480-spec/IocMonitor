using IocMonitor.Domain.Base.Domain;

namespace IocMonitor.Domain.Base.Data;
 
public interface ICommandHandler
{
    Task AddAsync<T>(T entity, CancellationToken cancellationToken = default) where T : Entity;
    Task UpdateAsync<T>(T entity, CancellationToken cancellationToken = default) where T : Entity;
}