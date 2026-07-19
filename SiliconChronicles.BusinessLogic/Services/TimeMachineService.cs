using SiliconChronicles.BusinessLogic.Interfaces;
using SiliconChronicles.BusinessLogic.Data;
using SiliconChronicles.Models.Models;
using Spectre.Console;

namespace SiliconChronicles.BusinessLogic.Services
{
    public class TimeMachineService : BaseServiceCommon, ITimeMachineService
    {
        public async Task TimeMachineMenu()
        {
            var continueLoop = true;

            while (continueLoop)
            {
                Console.Clear();

                var historyData = ComputerHistoryData.GetHistoryByYear();

                var selectionPrompt = new SelectionPrompt<ComputerItem>()
                    .Title("TIME MACHINE")
                    .UseConverter(item => item.Name);
                
                var backOption = new ComputerItem { Id = Guid.Empty, Name = "Back to Main Menu" };
                selectionPrompt.AddChoices([backOption]);

                foreach (var yearGroup in historyData.OrderBy(x => x.Key))
                {
                    var yearData = yearGroup.Value;
                    var allItems = new List<ComputerItem>();

                    allItems.AddRange(yearData.Computers);

                    foreach (var fact in yearData.Facts)
                    {
                        allItems.Add(new ComputerItem
                        {
                            Id = fact.Id,
                            Name = fact.Name,
                            Description = fact.Description
                        });
                    }

                    selectionPrompt.AddChoiceGroup(
                        new ComputerItem { Id = Guid.Empty, Name = yearGroup.Key.ToString() },
                        allItems
                    );
                }

                var selectedItem = AnsiConsole.Prompt(selectionPrompt);

                Console.Clear();

                if (selectedItem.Id == Guid.Empty)
                {
                    break;
                }

                var panel = new Panel(selectedItem.Description)
                {
                    Header = new PanelHeader($"[bold]{selectedItem.Name}[/]"),
                    Border = BoxBorder.Rounded,
                    Padding = new Padding(2, 1)
                };

                AnsiConsole.Write(panel);
                AnsiConsole.WriteLine();

                var backChoice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .AddChoices(["Back"])
                        .HighlightStyle(new Style(foreground: Color.Green))
                );

                if (backChoice == "Back")
                {
                    continue;
                }
            }
        }
    }
}
