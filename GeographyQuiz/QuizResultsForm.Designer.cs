namespace GeographyQuiz
{
    partial class QuizResultsForm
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
            tableLayout = new TableLayoutPanel();
            summaryLabel = new Label();
            SuspendLayout();
            
            // summaryLabel
            summaryLabel.Dock = DockStyle.Top;
            summaryLabel.Height = 60;
            summaryLabel.TextAlign = ContentAlignment.MiddleCenter;
            summaryLabel.Name = "summaryLabel";
            summaryLabel.BackColor = Color.Transparent;
            
            // tableLayout
            tableLayout.ColumnCount = 3;
            tableLayout.Dock = DockStyle.Fill;
            tableLayout.AutoScroll = true;
            tableLayout.Name = "tableLayout";
            tableLayout.BackColor = Color.Transparent;
            
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            
            // QuizResultsForm
            Text = "Quiz Results";
            Size = new Size(800, 600);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackgroundImage = Properties.Resources.GeographyQuizBackground;
            
            Controls.Add(tableLayout);
            Controls.Add(summaryLabel);
            
            ResumeLayout(false);
        }

        // Declare controls
        private TableLayoutPanel tableLayout;
        private Label summaryLabel;
    }
}