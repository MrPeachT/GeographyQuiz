using Timer = System.Windows.Forms.Timer;

namespace GeographyQuiz
{
    public partial class PlayPage : Form
    {
        private readonly IQuizManager quizManager;
        private readonly QuizDisplay quizDisplay;
        private Question currentQuestion;
        private int currentQuestionIndex;
        private Dictionary<int, string> tempAnswers = new();
        private Timer quizTimer;
        private DateTime startTime;
        private bool quizFinished = false;

        internal Panel GetMultipleChoicePanel() => panelMultipleChoice;
        internal Panel GetOpenEndedPanel() => panelOpenEnded;
        internal Panel GetTrueFalsePanel() => panelTrueFalse;
        internal TextBox GetQuestionTextBox() => txtQuestion;
        internal TextBox GetAnswerTextBox() => txtAnswer;
        internal RadioButton GetTrueRadioButton() => rbTrue;
        internal RadioButton GetFalseRadioButton() => rbFalse;
        internal RadioButton GetOptionRadioButton(int index)
        {
            return index switch
            {
                1 => rbOption1,
                2 => rbOption2,
                3 => rbOption3,
                4 => rbOption4,
                _ => throw new ArgumentOutOfRangeException(nameof(index))
            };
        }
        
        public PlayPage(IQuizManager manager)
        {
            InitializeComponent();
            quizManager = manager ?? throw new ArgumentNullException(nameof(manager));
            quizDisplay = new QuizDisplay(this);
            SetupTimer();
        }
        
        private void UpdateQuestionDisplay()
        {
            currentQuestion = quizManager.GetQuestion(currentQuestionIndex);
            lblQuestionNumber.Text = $"Question {currentQuestionIndex} of {quizManager.QuestionCount}";
            quizDisplay.DisplayQuestion(currentQuestion);

            // Restore previous answer if exists
            if (tempAnswers.ContainsKey(currentQuestionIndex))
            {
                quizDisplay.SetAnswer(currentQuestion, tempAnswers[currentQuestionIndex]);
            }
        }

        private void SetupTimer() // For realtime timer
        {
            quizTimer = new Timer
            {
                Interval = 1000 // 1 second
            };
            quizTimer.Tick += TimerTick;
        }

        private void TimerTick(object sender, EventArgs e)
        {
            var elapsed = DateTime.Now - startTime;
            lblTimer.Text = $"Time: {elapsed:mm\\:ss}";
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            try
            {
                // If quiz is finished and user clicks Start again, reset everything
                if (quizFinished)
                {
                    // Reset quiz state
                    quizFinished = false;
                    currentQuestionIndex = 0;
                    tempAnswers.Clear();
            
                    // Reset timer
                    lblTimer.Text = "Time: 00:00";
            
                    // Make question controls visible again
                    txtQuestion.Visible = true;
            
                    // Hide Back to Home button
                    btnBackToHome.Visible = false;
                }
        
                StartQuiz();
            }
            catch (Exception ex)
            {
                ShowError("Failed to start quiz", ex);
            }
        }

        private void StartQuiz()
        {
            try
            {
                quizManager.StartQuiz();
                currentQuestionIndex = 1;
                tempAnswers.Clear();
                startTime = DateTime.Now;
                quizTimer.Start();

                // Hide start button
                btnStart.Enabled = false;
                btnStart.Visible = false; 

                // Show and enable navigation buttons
                btnPrevious.Visible = true; 
                btnNext.Visible = true;
                btnSubmit.Visible = true;   
                btnSubmit.Enabled = true;
                
                btnBackToHome.Visible = true;
                btnBackToHome.Enabled = true;

                UpdateQuestionDisplay();
                UpdateNavigationButtons();
            }
            catch (Exception ex)
            {
                ShowError("Failed to start quiz", ex);
            }
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (!HasAnswerSelected())
            {
                MessageBox.Show("Please select an answer before proceeding.", 
                    "Answer Required", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
                return;
            }

            StoreCurrentAnswer();

            if (currentQuestionIndex == quizManager.QuestionCount)
            {
                // If it's the last question, submit the quiz
                SubmitAllAnswers();
                FinishQuiz();
            }
            else
            {
                // If not the last question, just move to next
                currentQuestionIndex++;
                UpdateQuestionDisplay();
                UpdateNavigationButtons();
            }
        }
        
        private void BtnBackToHome_Click(object sender, EventArgs e)
        {
            this.Close(); // Close PlayPage Form back to HomePage Form
        }
        
        private bool HasAnswerSelected()
        {
            string currentAnswer = quizDisplay.GetCurrentAnswer(currentQuestion);
            return !string.IsNullOrEmpty(currentAnswer);
        }

        private void StoreCurrentAnswer()
        {
            string answer = quizDisplay.GetCurrentAnswer(currentQuestion);
            if (!string.IsNullOrEmpty(answer))
            {
                tempAnswers[currentQuestionIndex] = answer;
            }
        }

        private void UpdateNavigationButtons()
        {
            btnPrevious.Enabled = currentQuestionIndex > 1;
            btnNext.Enabled = currentQuestionIndex < quizManager.QuestionCount;
            btnSubmit.Text = currentQuestionIndex == quizManager.QuestionCount ? "Submit Quiz" : "Submit";
        }

        private void SubmitAllAnswers()
        {
            foreach (var answer in tempAnswers)
            {
                quizManager.SubmitAnswer(answer.Key, answer.Value);
            }
        }
        
        private void BtnPrevious_Click(object sender, EventArgs e)
        {
            if (currentQuestionIndex > 1)
            {
                // Store current answer before moving
                StoreCurrentAnswer();
                currentQuestionIndex--;
                UpdateQuestionDisplay();
                UpdateNavigationButtons();
            }
        }
        
        private void BtnNext_Click(object sender, EventArgs e)
        {
            if (!HasAnswerSelected())
            {
                MessageBox.Show("Please select an answer before proceeding.", 
                    "Answer Required", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
                return;
            }

            StoreCurrentAnswer();
    
            if (currentQuestionIndex < quizManager.QuestionCount)
            {
                currentQuestionIndex++;
                UpdateQuestionDisplay();
                UpdateNavigationButtons();
            }
        }

        private void FinishQuiz()
        {
            try
            {
                var result = quizManager.FinishQuiz();
                quizTimer.Stop();
                quizFinished = true;

                // Show results in the new form
                using var resultsForm = new QuizResultsForm(result, tempAnswers, quizManager);
                resultsForm.ShowDialog(this);

                // Hide quiz controls
                btnPrevious.Visible = false;
                btnNext.Visible = false;
                btnSubmit.Visible = false;
                txtQuestion.Visible = false;
                panelMultipleChoice.Visible = false;
                panelOpenEnded.Visible = false;
                panelTrueFalse.Visible = false;

                // Show and enable Start button for restart
                btnStart.Visible = true;
                btnStart.Enabled = true;  
                btnStart.Text = "Restart Quiz";
        
                btnBackToHome.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error finishing quiz: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowError(string message, Exception ex)
        {
            MessageBox.Show($"{message}: {ex.Message}", "Error", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!quizFinished && e.CloseReason == CloseReason.UserClosing)
            {
                var result = MessageBox.Show(
                    "Are you sure you want to quit the quiz? Your progress will be lost.",
                    "Confirm Exit",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                    return;
                }
            }
            base.OnFormClosing(e);
        }
    }
}