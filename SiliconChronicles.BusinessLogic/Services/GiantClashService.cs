using SiliconChronicles.BusinessLogic.Interfaces;
using SiliconChronicles.BusinessLogic.Data;
using SiliconChronicles.Models.Models;
using Spectre.Console;

namespace SiliconChronicles.BusinessLogic.Services
{
    public class GiantClashService : BaseServiceCommon, IGiantClashService
    {
        public async Task GiantClashMenu()
        {
            bool continueLoop = true;

            while (continueLoop)
            {
                Console.Clear();

                var firstComputer = SelectComputer("Select FIRST computer for comparison");

                if (firstComputer == null)
                {
                    break;
                }

                Console.Clear();

                var secondComputer = SelectComputer("Select SECOND computer for comparison");

                if (secondComputer == null)
                {
                    break;
                }

                Console.Clear();

                DisplayComparisonTable(firstComputer, secondComputer);

                AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .AddChoices(["Back"])
                        .HighlightStyle(new Style(foreground: Color.Green))
                );
            }
        }

        private ComputerItem? SelectComputer(string title)
        {
            var computersByYear = ComputerHistoryData.GetComputersByYear();

            var selectionPrompt = new SelectionPrompt<ComputerItem>()
                .Title(title)
                .UseConverter(item => item.Name)
                .PageSize(10)
                .MoreChoicesText("[grey](move down to reveal)[/]");
            var backOption = new ComputerItem { Id = Guid.Empty, Name = "Back to Main Menu" };
            selectionPrompt.AddChoices([backOption]);

            foreach (var yearGroup in computersByYear.OrderBy(x => x.Key))
            {
                if(yearGroup.Value.Count == 0)
                    continue;

                selectionPrompt.AddChoiceGroup(
                    new ComputerItem { Id = Guid.Empty, Name = yearGroup.Key.ToString() },
                    yearGroup.Value
                );
            }

            var selectedItem = AnsiConsole.Prompt(selectionPrompt);

            // If year group selected, return null to skip
            if (selectedItem.Id == Guid.Empty)
            {
                return null;
            }

            return selectedItem;
        }

        private void DisplayComparisonTable(ComputerItem computer1, ComputerItem computer2)
        {
            var table = new Table();
            table.Border(TableBorder.Rounded);
            table.AddColumn(new TableColumn("[bold yellow]Specification[/]").Centered());
            table.AddColumn(new TableColumn($"[bold cyan]{computer1.Name}[/]").Centered());
            table.AddColumn(new TableColumn($"[bold magenta]{computer2.Name}[/]").Centered());

            // Add rows
            table.AddRow("Year Introduced", computer1.YearIntroduced.ToString(), computer2.YearIntroduced.ToString());
            table.AddRow("Number System", computer1.NumberSystem.ToString(), computer2.NumberSystem.ToString());
            table.AddRow("Word Size (bits)", computer1.WordSize.ToString(), computer2.WordSize.ToString());
            table.AddRow("Clock Speed", 
                $"{computer1.ClockSpeed} {computer1.ClockSpeedUnit}", 
                $"{computer2.ClockSpeed} {computer2.ClockSpeedUnit}");
            table.AddRow("Memory Size (KB)", 
                computer1.MemorySize == 0 ? "N/A" : computer1.MemorySize.ToString(), 
                computer2.MemorySize == 0 ? "N/A" : computer2.MemorySize.ToString());
            table.AddRow("Operations/Second", 
                computer1.OperationsPerSecond.ToString("N0"), 
                computer2.OperationsPerSecond.ToString("N0"));

            AnsiConsole.Write(table);
            AnsiConsole.WriteLine();
        }
    }
}
