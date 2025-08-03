namespace GeographyQuiz
{
    public class QuizDisplay
    {
        private readonly PlayPage playPage;
        private readonly Panel multipleChoicePanel;
        private readonly Panel openEndedPanel;
        private readonly Panel trueFalsePanel;
        private readonly TextBox questionTextBox;
        private readonly RadioButton[] multipleChoiceOptions;
        private readonly TextBox openEndedAnswer;
        private readonly RadioButton rbTrue;
        private readonly RadioButton rbFalse;

        public QuizDisplay(PlayPage page)
        {
            playPage = page;
        
            // Get references from the Controls collection directly
            multipleChoicePanel = playPage.GetMultipleChoicePanel();
            openEndedPanel = playPage.GetOpenEndedPanel();
            trueFalsePanel = playPage.GetTrueFalsePanel();
            questionTextBox = playPage.GetQuestionTextBox();
            openEndedAnswer = playPage.GetAnswerTextBox();
            rbTrue = playPage.GetTrueRadioButton();
            rbFalse = playPage.GetFalseRadioButton();

            // Setup multiple choice options array
            multipleChoiceOptions = new RadioButton[4]
            {
                playPage.GetOptionRadioButton(1),
                playPage.GetOptionRadioButton(2),
                playPage.GetOptionRadioButton(3),
                playPage.GetOptionRadioButton(4)
            };
        }
        
        public void SetAnswer(Question question, string answer)
        {
            switch (question)
            {
                case MultipleChoiceQuestion:
                    if (int.TryParse(answer, out int index) && index >= 0 && index < multipleChoiceOptions.Length)
                    {
                        multipleChoiceOptions[index].Checked = true;
                    }
                    break;
                case OpenEndedQuestion:
                    openEndedAnswer.Text = answer;
                    break;
                case TrueFalseQuestion:
                    if (bool.TryParse(answer, out bool isTrue))
                    {
                        if (isTrue) rbTrue.Checked = true;
                        else rbFalse.Checked = true;
                    }
                    break;
            }
        }

        public void DisplayQuestion(Question question)
        {
            if (question == null) return;

            // Display question text
            questionTextBox.Text = question.Text;

            // Hide all panels first
            multipleChoicePanel.Visible = false;
            openEndedPanel.Visible = false;
            trueFalsePanel.Visible = false;

            // Reset all answers
            ResetAnswers();

            // Show appropriate panel and setup controls
            switch (question)
            {
                case MultipleChoiceQuestion mcq:
                    DisplayMultipleChoice(mcq);
                    break;
                case OpenEndedQuestion:
                    DisplayOpenEnded();
                    break;
                case TrueFalseQuestion:
                    DisplayTrueFalse();
                    break;
            }
        }

        private void DisplayMultipleChoice(MultipleChoiceQuestion question)
        {
            multipleChoicePanel.Visible = true;
            for (int i = 0; i < question.Options.Count && i < multipleChoiceOptions.Length; i++)
            {
                multipleChoiceOptions[i].Text = question.Options[i];
                multipleChoiceOptions[i].Visible = true;
            }
        }

        private void DisplayOpenEnded()
        {
            openEndedPanel.Visible = true;
        }

        private void DisplayTrueFalse()
        {
            trueFalsePanel.Visible = true;
        }

        private void ResetAnswers()
        {
            // Reset multiple choice
            foreach (var option in multipleChoiceOptions)
            {
                option.Checked = false;
            }

            // Reset open ended
            openEndedAnswer.Text = string.Empty;

            // Reset true/false
            rbTrue.Checked = false;
            rbFalse.Checked = false;
        }

        public string GetCurrentAnswer(Question question)
        {
            return question switch
            {
                MultipleChoiceQuestion => GetMultipleChoiceAnswer(),
                OpenEndedQuestion => openEndedAnswer.Text.Trim(),
                TrueFalseQuestion => GetTrueFalseAnswer(),
                _ => string.Empty
            };
        }

        private string GetMultipleChoiceAnswer()
        {
            for (int i = 0; i < multipleChoiceOptions.Length; i++)
            {
                if (multipleChoiceOptions[i].Checked)
                {
                    return i.ToString();
                }
            }
            return string.Empty;
        }

        private string GetTrueFalseAnswer()
        {
            if (rbTrue.Checked) return "True";
            if (rbFalse.Checked) return "False";
            return string.Empty;
        }
    }
}
