namespace GeographyQuiz
{
    public abstract class Question
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public string QuestionText => Text; // For backwards compatibility
        public abstract bool CheckAnswer(string answer);
        public abstract string GetCorrectAnswer();
    }
}
