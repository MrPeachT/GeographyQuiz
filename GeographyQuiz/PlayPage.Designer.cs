namespace GeographyQuiz
{
    partial class PlayPage
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblTimer = new Label();
            lblQuestionNumber = new Label();
            txtQuestion = new TextBox();
            btnStart = new Button();
            btnPrevious = new Button();
            btnNext = new Button();
            btnSubmit = new Button();
            btnBackToHome = new Button();
            panelMultipleChoice = new Panel();
            rbOption1 = new RadioButton();
            rbOption2 = new RadioButton();
            rbOption3 = new RadioButton();
            rbOption4 = new RadioButton();
            panelOpenEnded = new Panel();
            txtAnswer = new TextBox();
            panelTrueFalse = new Panel();
            rbTrue = new RadioButton();
            rbFalse = new RadioButton();
            panelMultipleChoice.SuspendLayout();
            panelOpenEnded.SuspendLayout();
            panelTrueFalse.SuspendLayout();
            SuspendLayout();
            
            // lblTitle
            
            lblTitle.Font = new Font("Arial", 20F, FontStyle.Bold);
            lblTitle.Location = new Point(200, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(400, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Geography Quiz";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.BackColor = Color.Transparent;
             
            // lblTimer
             
            lblTimer.Location = new Point(650, 30);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(100, 20);
            lblTimer.TabIndex = 1;
            lblTimer.Text = "Time: 00:00";
            lblTimer.BackColor = Color.Transparent;
             
            // lblQuestionNumber
             
            lblQuestionNumber.Location = new Point(50, 80);
            lblQuestionNumber.Name = "lblQuestionNumber";
            lblQuestionNumber.Size = new Size(200, 20);
            lblQuestionNumber.TabIndex = 2;
            lblQuestionNumber.Text = "Question 0 of 0";
            lblQuestionNumber.BackColor = Color.Transparent;
             
            // txtQuestion
             
            txtQuestion.Location = new Point(50, 110);
            txtQuestion.Multiline = true;
            txtQuestion.Name = "txtQuestion";
            txtQuestion.ReadOnly = true;
            txtQuestion.Size = new Size(700, 60);
            txtQuestion.TabIndex = 3;
             
            // All Buttons
             
            btnStart.BackColor = Color.LimeGreen;
            btnStart.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnStart.Location = new Point(300, 400);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(200, 40);
            btnStart.TabIndex = 7;
            btnStart.Text = "Start Quiz";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += BtnStart_Click;

            btnPrevious.BackColor = Color.AntiqueWhite;
            btnPrevious.Enabled = false;
            btnPrevious.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPrevious.Location = new Point(200, 400);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(100, 30);
            btnPrevious.TabIndex = 8;
            btnPrevious.Text = "Previous";
            btnPrevious.UseVisualStyleBackColor = false;
            btnPrevious.Visible = false;
            btnPrevious.Click += BtnPrevious_Click;

            btnNext.BackColor = Color.AntiqueWhite;
            btnNext.Enabled = false;
            btnNext.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNext.Location = new Point(500, 400);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(100, 30);
            btnNext.TabIndex = 8;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Visible = false;
            btnNext.Click += BtnNext_Click;

            btnSubmit.BackColor = Color.LimeGreen;
            btnSubmit.Enabled = false;
            btnSubmit.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnSubmit.Location = new Point(300, 400);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(200, 40);
            btnSubmit.TabIndex = 9;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Visible = false;
            btnSubmit.Click += BtnSubmit_Click;

            btnBackToHome.BackColor = SystemColors.ActiveCaption;
            btnBackToHome.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBackToHome.Location = new Point(330, 446);
            btnBackToHome.Name = "btnBackToHome";
            btnBackToHome.Size = new Size(139, 30);
            btnBackToHome.TabIndex = 10;
            btnBackToHome.Text = "Back to Home";
            btnBackToHome.UseVisualStyleBackColor = false;
            btnBackToHome.Click += BtnBackToHome_Click;
             
            // panelMultipleChoice
             
            panelMultipleChoice.Controls.Add(rbOption1);
            panelMultipleChoice.Controls.Add(rbOption2);
            panelMultipleChoice.Controls.Add(rbOption3);
            panelMultipleChoice.Controls.Add(rbOption4);
            panelMultipleChoice.Location = new Point(50, 180);
            panelMultipleChoice.Name = "panelMultipleChoice";
            panelMultipleChoice.Size = new Size(700, 200);
            panelMultipleChoice.TabIndex = 4;
            panelMultipleChoice.Visible = false;
            panelMultipleChoice.BackColor = Color.Transparent;
            panelMultipleChoice.BorderStyle = BorderStyle.None;
             
            // All rbOptions
             
            rbOption1.Location = new Point(20, 20);
            rbOption1.Name = "rbOption1";
            rbOption1.Size = new Size(600, 30);
            rbOption1.TabIndex = 0;

            rbOption2.Location = new Point(20, 60);
            rbOption2.Name = "rbOption2";
            rbOption2.Size = new Size(600, 30);
            rbOption2.TabIndex = 1;

            rbOption3.Location = new Point(20, 100);
            rbOption3.Name = "rbOption3";
            rbOption3.Size = new Size(600, 30);
            rbOption3.TabIndex = 2;

            rbOption4.Location = new Point(20, 140);
            rbOption4.Name = "rbOption4";
            rbOption4.Size = new Size(600, 30);
            rbOption4.TabIndex = 3;
             
            // panelOpenEnded
            
            panelOpenEnded.Controls.Add(txtAnswer);
            panelOpenEnded.Location = new Point(50, 180);
            panelOpenEnded.Name = "panelOpenEnded";
            panelOpenEnded.Size = new Size(700, 200);
            panelOpenEnded.TabIndex = 5;
            panelOpenEnded.Visible = false;
            panelOpenEnded.BackColor = Color.Transparent;
            panelOpenEnded.BorderStyle = BorderStyle.None;
             
            // txtAnswer
             
            txtAnswer.Location = new Point(20, 20);
            txtAnswer.Multiline = true;
            txtAnswer.Name = "txtAnswer";
            txtAnswer.Size = new Size(600, 100);
            txtAnswer.TabIndex = 0;
             
            // panelTrueFalse
             
            panelTrueFalse.Controls.Add(rbTrue);
            panelTrueFalse.Controls.Add(rbFalse);
            panelTrueFalse.Location = new Point(50, 180);
            panelTrueFalse.Name = "panelTrueFalse";
            panelTrueFalse.Size = new Size(700, 200);
            panelTrueFalse.TabIndex = 6;
            panelTrueFalse.Visible = false;
            panelTrueFalse.BackColor = Color.Transparent;
            panelTrueFalse.BorderStyle = BorderStyle.None;
             
            // rbTrue & rbFalse
             
            rbTrue.Location = new Point(20, 20);
            rbTrue.Name = "rbTrue";
            rbTrue.Size = new Size(100, 30);
            rbTrue.TabIndex = 0;
            rbTrue.Text = "True";

            rbFalse.Location = new Point(140, 20);
            rbFalse.Name = "rbFalse";
            rbFalse.Size = new Size(100, 30);
            rbFalse.TabIndex = 1;
            rbFalse.Text = "False";
             
            // PlayPage
             
            BackgroundImage = Properties.Resources.GeographyQuizBackground;
            ClientSize = new Size(782, 485);
            Controls.Add(lblTitle);
            Controls.Add(lblTimer);
            Controls.Add(lblQuestionNumber);
            Controls.Add(txtQuestion);
            Controls.Add(panelMultipleChoice);
            Controls.Add(panelOpenEnded);
            Controls.Add(panelTrueFalse);
            Controls.Add(btnStart);
            Controls.Add(btnPrevious);
            Controls.Add(btnNext);
            Controls.Add(btnSubmit);
            Controls.Add(btnBackToHome);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "PlayPage";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quiz";
            panelMultipleChoice.ResumeLayout(false);
            panelOpenEnded.ResumeLayout(false);
            panelOpenEnded.PerformLayout();
            panelTrueFalse.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        // Declare controls
        private Label lblTitle;
        private Label lblTimer;
        private Label lblQuestionNumber;
        private TextBox txtQuestion;
        private Panel panelMultipleChoice;
        private Panel panelOpenEnded;
        private Panel panelTrueFalse;
        private RadioButton rbOption1;
        private RadioButton rbOption2;
        private RadioButton rbOption3;
        private RadioButton rbOption4;
        private TextBox txtAnswer;
        private RadioButton rbTrue;
        private RadioButton rbFalse;
        private Button btnStart;
        private Button btnPrevious;
        private Button btnNext;
        private Button btnSubmit;
        private Button btnBackToHome;
    }
}