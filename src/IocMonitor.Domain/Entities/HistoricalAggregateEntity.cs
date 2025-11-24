using IocMonitor.Domain.Base.Domain;

namespace IocMonitor.Domain.Entities
{
    public class HistoricalAggregateEntity : Entity
    { 
        public Guid DeviceId { get; set; }
        public required DeviceEntity Device { get; set; }
        public double Aggregate { get; set; }
        public required string Metric { get; set; }

        public DateTime Bucket { get; set; }  

        public double Min { get; set; }
        public double Max { get; set; }
        public double Avg { get; set; }
        public long Count { get; set; }
    }
}
