using SiliconChronicles.BusinessLogic.Models;

namespace SiliconChronicles.BusinessLogic.Data
{
    public static class QuizData
    {
        public static List<QuizQuestion> GetQuizQuestions()
        {
            return new List<QuizQuestion>
            {
                new QuizQuestion
                {
                    Question = "What year was the ENIAC computer introduced?",
                    Answers = ["1943", "1945", "1950", "1948"],
                    CorrectAnswerIndex = 1
                },
                new QuizQuestion
                {
                    Question = "Who is considered the first computer programmer?",
                    Answers = ["Charles Babbage", "Alan Turing", "Ada Lovelace", "Grace Hopper"],
                    CorrectAnswerIndex = 2
                },
                new QuizQuestion
                {
                    Question = "What does CPU stand for?",
                    Answers = ["Central Process Unit", "Computer Processing Unit", "Central Processing Unit", "Central Program Unit"],
                    CorrectAnswerIndex = 2
                },
                new QuizQuestion
                {
                    Question = "Which company developed the first commercially available computer mouse?",
                    Answers = ["IBM", "Apple", "Xerox", "Microsoft"],
                    CorrectAnswerIndex = 2
                },
                new QuizQuestion
                {
                    Question = "What was the first computer virus called?",
                    Answers = ["Creeper", "Worm", "Melissa", "ILOVEYOU"],
                    CorrectAnswerIndex = 0
                },
                new QuizQuestion
                {
                    Question = "In what year was the World Wide Web invented?",
                    Answers = ["1985", "1989", "1991", "1993"],
                    CorrectAnswerIndex = 1
                },
                new QuizQuestion
                {
                    Question = "What does RAM stand for?",
                    Answers = ["Random Access Memory", "Read Access Memory", "Rapid Access Memory", "Real Application Memory"],
                    CorrectAnswerIndex = 0
                },
                new QuizQuestion
                {
                    Question = "Who co-founded Apple Computer with Steve Jobs?",
                    Answers = ["Bill Gates", "Paul Allen", "Steve Wozniak", "Tim Cook"],
                    CorrectAnswerIndex = 2
                },
                new QuizQuestion
                {
                    Question = "What was the first video game ever created?",
                    Answers = ["Pong", "Space Invaders", "Tennis for Two", "Pac-Man"],
                    CorrectAnswerIndex = 2
                },
                new QuizQuestion
                {
                    Question = "Which programming language was developed by James Gosling?",
                    Answers = ["Python", "Java", "C++", "JavaScript"],
                    CorrectAnswerIndex = 1
                },
                new QuizQuestion
                {
                    Question = "What does HTTP stand for?",
                    Answers = ["HyperText Transfer Protocol", "High Transfer Text Protocol", "HyperText Transport Protocol", "High Tech Transfer Protocol"],
                    CorrectAnswerIndex = 0
                },
                new QuizQuestion
                {
                    Question = "Which company created the first microprocessor (Intel 4004)?",
                    Answers = ["AMD", "Intel", "Motorola", "IBM"],
                    CorrectAnswerIndex = 1
                },
                new QuizQuestion
                {
                    Question = "What year was Microsoft founded?",
                    Answers = ["1972", "1975", "1978", "1980"],
                    CorrectAnswerIndex = 1
                },
                new QuizQuestion
                {
                    Question = "What does GPU stand for?",
                    Answers = ["General Processing Unit", "Graphics Processing Unit", "Graphical Program Unit", "General Program Unit"],
                    CorrectAnswerIndex = 1
                },
                new QuizQuestion
                {
                    Question = "Who invented the concept of the Turing Machine?",
                    Answers = ["John von Neumann", "Claude Shannon", "Alan Turing", "Charles Babbage"],
                    CorrectAnswerIndex = 2
                },
                new QuizQuestion
                {
                    Question = "What was the first IBM PC operating system called?",
                    Answers = ["MS-DOS", "Windows 1.0", "PC-DOS", "CP/M"],
                    CorrectAnswerIndex = 0
                },
                new QuizQuestion
                {
                    Question = "How many bits are in a byte?",
                    Answers = ["4", "8", "16", "32"],
                    CorrectAnswerIndex = 1
                },
                new QuizQuestion
                {
                    Question = "What does BIOS stand for?",
                    Answers = ["Basic Internal Operating System", "Basic Input/Output System", "Binary Input/Output System", "Boot Input/Output System"],
                    CorrectAnswerIndex = 1
                },
                new QuizQuestion
                {
                    Question = "Which computer was known as the first portable computer?",
                    Answers = ["Osborne 1", "IBM 5100", "Commodore 64", "Apple II"],
                    CorrectAnswerIndex = 0
                },
                new QuizQuestion
                {
                    Question = "What year was the transistor invented?",
                    Answers = ["1945", "1947", "1950", "1952"],
                    CorrectAnswerIndex = 1
                }
            };
        }
    }
}
