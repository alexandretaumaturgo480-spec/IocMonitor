using IocMonitor.Domain.Base.Data;
using IocMonitor.Domain.Entities;
using System.Linq.Expressions;

namespace IocMonitor.Application.Commands.ProcessTelemetry.Specifications
{
    internal class GetRulesForDeviceAndMetricSpecification : SpecificationBase<RuleEntity>
    {
        private readonly Guid _deviceId;
        private readonly string _metric;
        public GetRulesForDeviceAndMetricSpecification(Guid deviceId, string metric)
        {
            _deviceId = deviceId;
            _metric = metric;
        }
        public override Expression<Func<RuleEntity, bool>> ToExpression()
        {
            return rule => rule.DeviceId == _deviceId && rule.Metric == _metric &&
                           rule.Enabled;
        }


    }
}
