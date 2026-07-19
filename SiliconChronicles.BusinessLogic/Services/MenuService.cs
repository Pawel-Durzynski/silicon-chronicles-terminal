using SiliconChronicles.BusinessLogic.Interfaces;
using Spectre.Console;

namespace SiliconChronicles.BusinessLogic.Services
{
    public class MenuService : BaseServiceCommon, IMenuService
    {
        public async Task MainMenu()
        {

                var menuItems = new List<string>
                {
                    "Time Machine",
                    "Clash of the Giants",
                    "Computer History Quiz"
                };

                var selectedMenu = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("MAIN MENU")
                        .AddChoices(menuItems)
                );

                switch (selectedMenu)
                {
                    case "Time Machine":
                        await ServiceManager.TimeMachineService.TimeMachineMenu();
                        break;
                    case "Clash of the Giants":
                        await ServiceManager.GiantClashService.GiantClashMenu();
                        break;
                    case "Computer History Quiz":
                        await ServiceManager.QuizService.QuizMenu();
                        break;
                }

                await ServiceManager.StartService.Start();
        }
    }
}
