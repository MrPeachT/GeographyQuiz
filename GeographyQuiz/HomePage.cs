namespace GeographyQuiz
{
    public partial class HomePage : Form
    {
        private readonly QuizManager quizManager;

        public HomePage()
        {
            InitializeComponent();
            quizManager = new QuizManager();
        }

        private void BtnPlay_Click(object sender, EventArgs e)
        {
            if (quizManager.QuestionCount == 0)
            {
                MessageBox.Show(
                    "No questions available. Please add some questions first!",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                var playPage = new PlayPage(quizManager);
                playPage.ShowDialog(this);
            }
            catch (Exception ex)
            {
                ShowError("Failed to start quiz", ex);
            }
        }

        private void BtnManageQuestions_Click(object sender, EventArgs e)
        {
            try
            {
                using var poolPage = new QuizPoolPage(quizManager);
                poolPage.ShowDialog(this);
            }
            catch (Exception ex)
            {
                ShowError("Failed to open question manager", ex);
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            if (ConfirmExit())
            {
                Application.Exit();
            }
        }

        private void ShowError(string message, Exception ex)
        {
            MessageBox.Show(
                $"{message}: {ex.Message}",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        private bool ConfirmExit()
        {
            return MessageBox.Show(
                "Are you sure you want to exit?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) == DialogResult.Yes;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && !ConfirmExit())
            {
                e.Cancel = true;
            }
            base.OnFormClosing(e);
        }
    }
}