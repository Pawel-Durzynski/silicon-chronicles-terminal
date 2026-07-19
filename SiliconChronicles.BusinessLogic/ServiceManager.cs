using SiliconChronicles.BusinessLogic.Interfaces;

namespace SiliconChronicles.BusinessLogic
{
    public class ServiceManager : IServiceManager
    {
        public IQuizService QuizService { get; set; }
        public IMenuService MenuService { get; set; }
        public IStartService StartService { get; set; }
        public ITimeMachineService TimeMachineService { get; set; }
        public IGiantClashService GiantClashService { get; set; }
    }
}
