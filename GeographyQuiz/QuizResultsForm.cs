
using System.Drawing;

namespace GeographyQuiz
{
    public partial class QuizResultsForm : Form
    {
        public QuizResultsForm(QuizResult result, Dictionary<int, string> userAnswers, IQuizManager quizManager)
        {
            InitializeComponent();
            PopulateResults(result, userAnswers, quizManager);
        }

        private void PopulateResults(QuizResult result, Dictionary<int, string> userAnswers, IQuizManager quizManager)
        {
            summaryLabel.Text = $"Quiz completed!\nCorrect answers: {result.CorrectAnswers} out of {result.TotalQuestions}\n" +
                               $"Time taken: {result.TimeTaken:F1} minutes";

            // Add headers
            tableLayout.Controls.Add(new Label { Text = "Question", Font = new Font(Font, FontStyle.Bold) }, 0, 0);
            tableLayout.Controls.Add(new Label { Text = "Your Answer", Font = new Font(Font, FontStyle.Bold) }, 1, 0);
            tableLayout.Controls.Add(new Label { Text = "Correct Answer", Font = new Font(Font, FontStyle.Bold) }, 2, 0);

            // Add questions and answers
            int row = 1;
            foreach (var answer in userAnswers)
            {
                var question = quizManager.GetQuestion(answer.Key);
                if (question == null) continue;

                var isCorrect = question.CheckAnswer(answer.Value);
                var color = isCorrect ? Color.Green : Color.Red;

                tableLayout.Controls.Add(new Label 
                { 
                    Text = question.Text,
                    AutoSize = true
                }, 0, row);

                tableLayout.Controls.Add(new Label 
                { 
                    Text = FormatAnswer(question, answer.Value),
                    ForeColor = color
                }, 1, row);

                tableLayout.Controls.Add(new Label 
                { 
                    Text = FormatAnswer(question, question.GetCorrectAnswer()),
                    ForeColor = Color.Green
                }, 2, row);

                row++;
            }

            // Adjust layout
            tableLayout.Location = new Point(0, summaryLabel.Bottom);
            tableLayout.Size = new Size(ClientSize.Width, ClientSize.Height - summaryLabel.Height);
        }

        private string FormatAnswer(Question question, string answer)
        {
            return question switch
            {
                MultipleChoiceQuestion mcq when int.TryParse(answer, out int idx) 
                    => mcq.Options[idx],
                TrueFalseQuestion => answer,
                OpenEndedQuestion => answer,
                _ => answer
            };
        }
    }
}