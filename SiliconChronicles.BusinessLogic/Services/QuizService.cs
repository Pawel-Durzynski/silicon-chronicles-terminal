using SiliconChronicles.BusinessLogic.Data;
using SiliconChronicles.BusinessLogic.Interfaces;
using SiliconChronicles.BusinessLogic.Models;
using Spectre.Console;

namespace SiliconChronicles.BusinessLogic.Services
{
    public class QuizService : BaseServiceCommon, IQuizService
    {
        public async Task QuizMenu()
        {
            Console.Clear();

            var allQuestions = QuizData.GetQuizQuestions();
            var random = new Random();
            var selectedQuestions = allQuestions.OrderBy(x => random.Next()).Take(10).ToList();

            int score = 0;

            for (int i = 0; i < selectedQuestions.Count; i++)
            {
                Console.Clear();

                var question = selectedQuestions[i];

                AnsiConsole.MarkupLine($"[bold yellow]Question {i + 1} of 10[/]\n");
                AnsiConsole.MarkupLine($"[bold cyan]{question.Question}[/]\n");

                var selectedAnswer = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .AddChoices(question.Answers)
                        .HighlightStyle(new Style(foreground: Color.Green))
                );

                bool isCorrect = Array.IndexOf(question.Answers, selectedAnswer) == question.CorrectAnswerIndex;

                if (isCorrect)
                {
                    score++;
                }

                Console.Clear();
                DisplayResultFiglet(isCorrect, question);

                AnsiConsole.MarkupLine("\n[grey]Press any key to continue...[/]");
                Console.ReadKey(true);
            }

            Console.Clear();
            DisplayScoreFiglet(score);

            AnsiConsole.MarkupLine("\n[grey]Press any key to return to main menu...[/]");
            Console.ReadKey(true);
            Console.Clear();
        }

        private void DisplayResultFiglet(bool isCorrect, QuizQuestion question)
        {
            if (isCorrect)
            {
                AnsiConsole.Write(
                    new FigletText("CORRECT!")
                        .Centered()
                        .Color(Color.Green));
            }
            else
            {
                AnsiConsole.Write(
                    new FigletText("INCORRECT!")
                        .Centered()
                        .Color(Color.Red));

                AnsiConsole.MarkupLine($"\n[dim]The correct answer was: [bold]{question.Answers[question.CorrectAnswerIndex]}[/][/]");
            }
        }

        private void DisplayScoreFiglet(int score)
        {
            AnsiConsole.Write(
                new FigletText($"Score: {score}/10")
                    .Centered()
                    .Color(Color.Yellow));

            AnsiConsole.MarkupLine($"\n[bold cyan]You got {score} out of 10 questions correct![/]");

            if (score == 10)
            {
                AnsiConsole.MarkupLine("[bold green]Perfect score! You're a computer history expert![/]");
            }
            else if (score >= 7)
            {
                AnsiConsole.MarkupLine("[bold green]Great job! You know your computer history![/]");
            }
            else if (score >= 5)
            {
                AnsiConsole.MarkupLine("[bold yellow]Not bad! Keep learning about computer history![/]");
            }
            else
            {
                AnsiConsole.MarkupLine("[bold red]Keep studying! There's so much to learn about computer history![/]");
            }
        }
    }
}
