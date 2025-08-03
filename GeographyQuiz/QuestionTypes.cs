namespace GeographyQuiz
{
    public class MultipleChoiceQuestion : Question
    {
        public List<string> Options { get; set; } = new();
        public int CorrectAnswerIndex { get; set; }

        public override bool CheckAnswer(string answer)
        {
            return int.TryParse(answer, out int chosen) && chosen == CorrectAnswerIndex;
        }

        public override string GetCorrectAnswer()
        {
            return CorrectAnswerIndex.ToString();
        }
    }

    public class OpenEndedQuestion : Question
    {
        public List<string> AcceptableAnswers { get; set; } = new();

        public override bool CheckAnswer(string answer)
        {
            return AcceptableAnswers.Any(x => 
                x.Equals(answer?.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public override string GetCorrectAnswer()
        {
            return AcceptableAnswers.FirstOrDefault() ?? string.Empty;
        }
    }

    public class TrueFalseQuestion : Question
    {
        public bool CorrectAnswer { get; set; }

        public override bool CheckAnswer(string answer)
        {
            return bool.TryParse(answer, out bool result) && result == CorrectAnswer;
        }

        public override string GetCorrectAnswer()
        {
            return CorrectAnswer.ToString();
        }
    }
}
