namespace GeographyQuiz
{
    public class QuizManager : IQuizManager
    {
        private readonly List<Question> questions = new();
        private readonly Dictionary<int, string> answers = new();
        private bool isQuizActive;
        private DateTime startTime;

        public int QuestionCount => questions.Count;
        public bool IsQuizActive => isQuizActive;

        public void AddQuestion(Question question)
        {
            question.Id = questions.Count + 1;
            questions.Add(question);
        }

        public void RemoveQuestion(int id)
        {
            var question = questions.FirstOrDefault(q => q.Id == id);
            if (question != null)
            {
                questions.Remove(question);
                ReorderQuestions();
            }
        }

        public Question? GetQuestion(int id)
        {
            return questions.FirstOrDefault(q => q.Id == id);
        }

        public void UpdateQuestion(int questionId, Question question)
        {
            if (questionId < 1 || questionId > questions.Count)
                throw new ArgumentOutOfRangeException(nameof(questionId));
            
            question.Id = questionId;
            questions[questionId - 1] = question;
        }

        private void ReorderQuestions()
        {
            for (int i = 0; i < questions.Count; i++)
            {
                questions[i].Id = i + 1;
            }
        }

        public void StartQuiz()
        {
            if (questions.Count == 0)
                throw new InvalidOperationException("No questions available");

            answers.Clear();
            isQuizActive = true;
            startTime = DateTime.Now;
        }

        public void SubmitAnswer(int questionId, string answer)
        {
            if (!isQuizActive)
                throw new InvalidOperationException("Quiz is not active");

            answers[questionId] = answer;
        }

        public QuizResult FinishQuiz()
        {
            if (!isQuizActive)
                throw new InvalidOperationException("Quiz is not active");

            var result = new QuizResult
            {
                TotalQuestions = questions.Count,
                CorrectAnswers = CountCorrectAnswers(),
                TimeTaken = (DateTime.Now - startTime).TotalMinutes
            };

            isQuizActive = false;
            return result;
        }

        private int CountCorrectAnswers()
        {
            int correct = 0;
            foreach (var answer in answers)
            {
                var question = GetQuestion(answer.Key);
                if (question?.CheckAnswer(answer.Value) == true)
                    correct++;
            }
            return correct;
        }
    }
}