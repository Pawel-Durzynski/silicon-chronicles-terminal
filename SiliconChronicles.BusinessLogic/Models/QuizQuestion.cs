namespace SiliconChronicles.BusinessLogic.Models
{
    public class QuizQuestion
    {
        public string Question { get; set; } = string.Empty;
        public string[] Answers { get; set; } = [];
        public int CorrectAnswerIndex { get; set; }
    }
}
