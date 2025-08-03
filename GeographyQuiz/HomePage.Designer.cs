namespace GeographyQuiz
{
    partial class HomePage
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
            btnPlay = new Button();
            btnManageQuestions = new Button();
            btnExit = new Button();
            SuspendLayout();
            
            // lblTitle
             
            lblTitle.Font = new Font("Arial", 24F, FontStyle.Bold);
            lblTitle.Location = new Point(100, 40);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(400, 60);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Geography Quiz";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.BackColor = Color.Transparent;
            
            // All Buttons
             
            btnPlay.BackColor = Color.LightGreen;
            btnPlay.Font = new Font("Arial", 12F);
            btnPlay.Location = new Point(200, 140);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(200, 50);
            btnPlay.TabIndex = 1;
            btnPlay.Text = "Play Quiz";
            btnPlay.UseVisualStyleBackColor = false;
            btnPlay.Click += BtnPlay_Click;

            btnManageQuestions.BackColor = Color.LightBlue;
            btnManageQuestions.Font = new Font("Arial", 12F);
            btnManageQuestions.Location = new Point(200, 210);
            btnManageQuestions.Name = "btnManageQuestions";
            btnManageQuestions.Size = new Size(200, 50);
            btnManageQuestions.TabIndex = 2;
            btnManageQuestions.Text = "Manage Questions";
            btnManageQuestions.UseVisualStyleBackColor = false;
            btnManageQuestions.Click += BtnManageQuestions_Click;

            btnExit.BackColor = Color.LightPink;
            btnExit.Font = new Font("Arial", 12F);
            btnExit.Location = new Point(200, 280);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(200, 50);
            btnExit.TabIndex = 3;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += BtnExit_Click;
             
            // HomePage
            
            BackgroundImage = Properties.Resources.GeographyQuizBackground;
            ClientSize = new Size(582, 353);
            Controls.Add(lblTitle);
            Controls.Add(btnPlay);
            Controls.Add(btnManageQuestions);
            Controls.Add(btnExit);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "HomePage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Geography Quiz";
            ResumeLayout(false);
        }

        // Declare controls
        private Label lblTitle;
        private Button btnPlay;
        private Button btnManageQuestions;
        private Button btnExit;
    }
}