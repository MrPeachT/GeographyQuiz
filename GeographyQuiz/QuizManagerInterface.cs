namespace GeographyQuiz
{
    public interface IQuizManager
    {
        int QuestionCount { get; }
        bool IsQuizActive { get; }
        void AddQuestion(Question question);
        void RemoveQuestion(int id);
        Question? GetQuestion(int id);
        void StartQuiz();
        void SubmitAnswer(int questionId, string answer);
        QuizResult FinishQuiz();
        void UpdateQuestion(int questionId, Question question);
    }
}
