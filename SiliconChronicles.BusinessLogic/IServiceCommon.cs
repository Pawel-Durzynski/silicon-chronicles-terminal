using AutoMapper;
using NLog;
using SiliconChronicles.Core.Configurations;

namespace SiliconChronicles.BusinessLogic
{
    public interface IServiceCommon
    {
        IServiceManager ServiceManager { get; set; }
        AppSettings AppSettings { get; set; }
        ILogger Logger { get; set; }
        IMapper Mapper { get; set; }
    }
}
