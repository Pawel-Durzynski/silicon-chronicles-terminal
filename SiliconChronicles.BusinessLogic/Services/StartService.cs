using SiliconChronicles.BusinessLogic.Interfaces;
using Spectre.Console;

namespace SiliconChronicles.BusinessLogic.Services
{
    public class StartService : BaseServiceCommon, IStartService
    {
        public async Task Start()
        {
            var figlet = new FigletText("Silicon");
            figlet.Centered();
            figlet.Color = Color.Red;
            AnsiConsole.Write(figlet);

            figlet = new FigletText("Chronicles");
            figlet.Centered();
            figlet.Color = Color.Red;
            AnsiConsole.Write(figlet);

            await ServiceManager.MenuService.MainMenu();
        }
    }
}
