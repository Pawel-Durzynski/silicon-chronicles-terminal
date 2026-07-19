using SiliconChronicles.BusinessLogic.Interfaces;

namespace SiliconChronicles.BusinessLogic
{
    public interface IServiceManager
    {
        IQuizService QuizService { get; set; }
        IMenuService MenuService { get; set; }
        IStartService StartService { get; set; }
        ITimeMachineService TimeMachineService { get; set; }
        IGiantClashService GiantClashService { get; set; }
    }
}
