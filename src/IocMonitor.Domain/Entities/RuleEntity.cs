using IocMonitor.Domain.Base.Domain;

namespace IocMonitor.Domain.Entities
{
    public class RuleEntity : Entity
    {
        public Guid DeviceId { get; set; }
        public DeviceEntity? Device { get; set; }
        public required string Metric { get; set; }

        public double Threshold { get; set; }
        public ERuleComparison Comparison { get; set; }

        public EAlertSeverity Severity { get; set; }
        public bool Enabled { get; set; } 

        public enum ERuleComparison
        {
            GreaterThan = 1,
            GreaterThanOrEqual = 2,
            LessThan = 3,
            LessThanOrEqual = 4
        }

        public enum EAlertSeverity
        {
            Info = 1,
            Warning = 2,
            Critical = 3
        }
    }
}
