using IocMonitor.Domain.Base.Domain;

namespace IocMonitor.Domain.Entities
{
    public class AlertEntity : Entity
    {
        public Guid DeviceId { get; set; }
        public required DeviceEntity Device { get; set; }
        public required string Metric { get; set; }
        public Guid RuleId { get; set; }

        public DateTime TriggeredAt { get; set; }
        public double Value { get; set; }

        public EAlertSeverity Severity { get; set; }

        public enum EAlertSeverity
        {
            Info = 1,
            Warning = 2,
            Critical = 3
        }
    }
}
