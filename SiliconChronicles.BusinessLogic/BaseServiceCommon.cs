using AutoMapper;
using SiliconChronicles.Core.Configurations;
using System.Transactions;
using NLog;

namespace SiliconChronicles.BusinessLogic
{
    public abstract class BaseServiceCommon : IServiceCommon
    {
        public IServiceManager ServiceManager { get; set; }
        public AppSettings AppSettings { get; set; }
        public IMapper Mapper { get; set; }
        public ILogger Logger { get; set; }

        protected TransactionScope CreateTransactionScope()
        {
            var options = new TransactionOptions
            {
                IsolationLevel = IsolationLevel.ReadCommitted,
                Timeout = AppSettings.DefaultTimeoutTimeSpan,
            };
            return new TransactionScope(TransactionScopeOption.Required, options, TransactionScopeAsyncFlowOption.Enabled);
        }
    }
}
