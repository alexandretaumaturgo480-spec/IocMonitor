namespace IocMonitor.Domain.Base.Data;

public interface ITransactionalHandler : ICommandHandler
{
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}