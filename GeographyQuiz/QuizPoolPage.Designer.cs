using System;
using System.Drawing;
using System.Windows.Forms;

namespace GeographyQuiz
{
    partial class QuizPoolPage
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
            cboQuestionType = new ComboBox();
            txtQuestion = new TextBox();
            lstQuestions = new ListBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnRemove = new Button();
            btnCancel = new Button();
            btnBackToHome = new Button();
            panelMultipleChoice = new Panel();
            optionTextBox1 = new TextBox();
            optionTextBox2 = new TextBox();
            optionTextBox3 = new TextBox();
            optionTextBox4 = new TextBox();
            correctAnswerCheckBox1 = new CheckBox();
            correctAnswerCheckBox2 = new CheckBox();
            correctAnswerCheckBox3 = new CheckBox();
            correctAnswerCheckBox4 = new CheckBox();
            panelOpenEnded = new Panel();
            txtAnswer = new TextBox();
            lblAlternative = new Label();
            txtAlternativeAnswers = new TextBox();
            panelTrueFalse = new Panel();
            rbTrue = new RadioButton();
            rbFalse = new RadioButton();
            lblQuizInfo = new Label();
            lblQuizBank = new Label();
            lblQuizType = new Label();
            lblQuizOption = new Label();
            panelMultipleChoice.SuspendLayout();
            panelOpenEnded.SuspendLayout();
            panelTrueFalse.SuspendLayout();
            SuspendLayout();
             
            // cboQuestionType
             
            cboQuestionType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboQuestionType.Items.AddRange(new object[] { "Multiple Choice", "Open Ended", "True/False" });
            cboQuestionType.Location = new Point(22, 124);
            cboQuestionType.Name = "cboQuestionType";
            cboQuestionType.Size = new Size(200, 28);
            cboQuestionType.TabIndex = 0;
            cboQuestionType.SelectedIndexChanged += CboQuestionType_SelectedIndexChanged;
             
            // txtQuestion
             
            txtQuestion.Location = new Point(20, 40);
            txtQuestion.Multiline = true;
            txtQuestion.Name = "txtQuestion";
            txtQuestion.Size = new Size(400, 50);
            txtQuestion.TabIndex = 1;
             
            // lstQuestions
             
            lstQuestions.Items.AddRange(new object[] { "No question..." });
            lstQuestions.Location = new Point(440, 40);
            lstQuestions.Name = "lstQuestions";
            lstQuestions.Size = new Size(320, 344);
            lstQuestions.TabIndex = 5;
            lstQuestions.SelectedIndexChanged += LstQuestions_SelectedIndexChanged;
             
            // All Buttons
             
            btnAdd.BackColor = Color.LightGreen;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.ForeColor = SystemColors.ActiveCaptionText;
            btnAdd.Location = new Point(20, 392);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(143, 48);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add Question";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += BtnAdd_Click;
 
            btnEdit.BackColor = Color.PapayaWhip;
            btnEdit.Enabled = false;
            btnEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEdit.ForeColor = SystemColors.ActiveCaptionText;
            btnEdit.Location = new Point(169, 392);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(143, 48);
            btnEdit.TabIndex = 7;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += BtnEdit_Click;

            btnRemove.BackColor = Color.LightCoral;
            btnRemove.Enabled = false;
            btnRemove.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRemove.ForeColor = SystemColors.ActiveCaptionText;
            btnRemove.Location = new Point(318, 392);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(143, 48);
            btnRemove.TabIndex = 8;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += BtnRemove_Click;

            btnCancel.BackColor = Color.LightCyan;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = SystemColors.ActiveCaptionText;
            btnCancel.Location = new Point(467, 392);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(143, 48);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Visible = false;
            btnCancel.Click += BtnCancel_Click;

            btnBackToHome.BackColor = Color.Thistle;
            btnBackToHome.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBackToHome.ForeColor = SystemColors.ActiveCaptionText;
            btnBackToHome.Location = new Point(616, 392);
            btnBackToHome.Name = "btnBackToHome";
            btnBackToHome.Size = new Size(144, 48);
            btnBackToHome.TabIndex = 10;
            btnBackToHome.Text = "Back to Home";
            btnBackToHome.UseVisualStyleBackColor = false;
            btnBackToHome.Click += BtnBackToHome_Click;
             
            // panelMultipleChoice
             
            panelMultipleChoice.Controls.Add(optionTextBox1);
            panelMultipleChoice.Controls.Add(optionTextBox2);
            panelMultipleChoice.Controls.Add(optionTextBox3);
            panelMultipleChoice.Controls.Add(optionTextBox4);
            panelMultipleChoice.Controls.Add(correctAnswerCheckBox1);
            panelMultipleChoice.Controls.Add(correctAnswerCheckBox2);
            panelMultipleChoice.Controls.Add(correctAnswerCheckBox3);
            panelMultipleChoice.Controls.Add(correctAnswerCheckBox4);
            panelMultipleChoice.Location = new Point(22, 186);
            panelMultipleChoice.Name = "panelMultipleChoice";
            panelMultipleChoice.Size = new Size(400, 200);
            panelMultipleChoice.TabIndex = 2;
            panelMultipleChoice.Visible = false;
            panelMultipleChoice.BackColor = Color.Transparent;
            panelMultipleChoice.BorderStyle = BorderStyle.None;
             
            // All optionTextBoxs
             
            optionTextBox1.Location = new Point(20, 20);
            optionTextBox1.Name = "optionTextBox1";
            optionTextBox1.Size = new Size(200, 27);
            optionTextBox1.TabIndex = 0;

            optionTextBox2.Location = new Point(20, 50);
            optionTextBox2.Name = "optionTextBox2";
            optionTextBox2.Size = new Size(200, 27);
            optionTextBox2.TabIndex = 1;

            optionTextBox3.Location = new Point(20, 80);
            optionTextBox3.Name = "optionTextBox3";
            optionTextBox3.Size = new Size(200, 27);
            optionTextBox3.TabIndex = 2;

            optionTextBox4.Location = new Point(20, 110);
            optionTextBox4.Name = "optionTextBox4";
            optionTextBox4.Size = new Size(200, 27);
            optionTextBox4.TabIndex = 3;
             
            // All correctAnswerCheckBox
             
            correctAnswerCheckBox1.Location = new Point(230, 20);
            correctAnswerCheckBox1.Name = "correctAnswerCheckBox1";
            correctAnswerCheckBox1.Size = new Size(100, 23);
            correctAnswerCheckBox1.TabIndex = 4;
            correctAnswerCheckBox1.Text = "Correct Answer";
            correctAnswerCheckBox1.CheckedChanged += CorrectAnswer_CheckedChanged;
            
            correctAnswerCheckBox2.Location = new Point(230, 50);
            correctAnswerCheckBox2.Name = "correctAnswerCheckBox2";
            correctAnswerCheckBox2.Size = new Size(100, 23);
            correctAnswerCheckBox2.TabIndex = 5;
            correctAnswerCheckBox2.Text = "Correct Answer";
            correctAnswerCheckBox2.CheckedChanged += CorrectAnswer_CheckedChanged;

            correctAnswerCheckBox3.Location = new Point(230, 80);
            correctAnswerCheckBox3.Name = "correctAnswerCheckBox3";
            correctAnswerCheckBox3.Size = new Size(100, 23);
            correctAnswerCheckBox3.TabIndex = 6;
            correctAnswerCheckBox3.Text = "Correct Answer";
            correctAnswerCheckBox3.CheckedChanged += CorrectAnswer_CheckedChanged;

            correctAnswerCheckBox4.Location = new Point(230, 110);
            correctAnswerCheckBox4.Name = "correctAnswerCheckBox4";
            correctAnswerCheckBox4.Size = new Size(100, 23);
            correctAnswerCheckBox4.TabIndex = 7;
            correctAnswerCheckBox4.Text = "Correct Answer";
            correctAnswerCheckBox4.CheckedChanged += CorrectAnswer_CheckedChanged;
             
            // panelOpenEnded
             
            panelOpenEnded.Controls.Add(txtAnswer);
            panelOpenEnded.Controls.Add(lblAlternative);
            panelOpenEnded.Controls.Add(txtAlternativeAnswers);
            panelOpenEnded.Location = new Point(22, 186);
            panelOpenEnded.Name = "panelOpenEnded";
            panelOpenEnded.Size = new Size(400, 200);
            panelOpenEnded.TabIndex = 3;
            panelOpenEnded.Visible = false;
            panelOpenEnded.BackColor = Color.Transparent;
            panelOpenEnded.BorderStyle = BorderStyle.None;
             
            // txtAnswer
             
            txtAnswer.Location = new Point(10, 10);
            txtAnswer.Multiline = true;
            txtAnswer.Name = "txtAnswer";
            txtAnswer.Size = new Size(380, 50);
            txtAnswer.TabIndex = 0;
             
            // lblAlternative
             
            lblAlternative.Location = new Point(10, 70);
            lblAlternative.Name = "lblAlternative";
            lblAlternative.Size = new Size(380, 20);
            lblAlternative.TabIndex = 1;
            lblAlternative.Text = "Alternative Answers (comma-separated):";
             
            // txtAlternativeAnswers
             
            txtAlternativeAnswers.Location = new Point(10, 95);
            txtAlternativeAnswers.Multiline = true;
            txtAlternativeAnswers.Name = "txtAlternativeAnswers";
            txtAlternativeAnswers.Size = new Size(380, 50);
            txtAlternativeAnswers.TabIndex = 2;
             
            // panelTrueFalse
             
            panelTrueFalse.Controls.Add(rbTrue);
            panelTrueFalse.Controls.Add(rbFalse);
            panelTrueFalse.Location = new Point(22, 186);
            panelTrueFalse.Name = "panelTrueFalse";
            panelTrueFalse.Size = new Size(400, 100);
            panelTrueFalse.TabIndex = 4;
            panelTrueFalse.Visible = false;
            panelTrueFalse.BackColor = Color.Transparent;
            panelTrueFalse.BorderStyle = BorderStyle.None;
             
            // rbTrue & rbFalse
             
            rbTrue.Location = new Point(10, 10);
            rbTrue.Name = "rbTrue";
            rbTrue.Size = new Size(100, 20);
            rbTrue.TabIndex = 0;
            rbTrue.Text = "True";
  
            rbFalse.Location = new Point(120, 10);
            rbFalse.Name = "rbFalse";
            rbFalse.Size = new Size(100, 20);
            rbFalse.TabIndex = 1;
            rbFalse.Text = "False";
             
            // lblQuizInfo
             
            lblQuizInfo.AutoSize = true;
            lblQuizInfo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblQuizInfo.Location = new Point(20, 9);
            lblQuizInfo.Name = "lblQuizInfo";
            lblQuizInfo.Size = new Size(202, 28);
            lblQuizInfo.TabIndex = 11;
            lblQuizInfo.Text = "Enter Question Info:";
            lblQuizInfo.BackColor = Color.Transparent;
            
            // lblQuizBank
            
            lblQuizBank.AutoSize = true;
            lblQuizBank.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblQuizBank.Location = new Point(440, 9);
            lblQuizBank.Name = "lblQuizBank";
            lblQuizBank.Size = new Size(141, 28);
            lblQuizBank.TabIndex = 12;
            lblQuizBank.Text = "Question List:";
            lblQuizBank.BackColor = Color.Transparent;
             
            // lblQuizType
             
            lblQuizType.AutoSize = true;
            lblQuizType.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblQuizType.Location = new Point(20, 93);
            lblQuizType.Name = "lblQuizType";
            lblQuizType.Size = new Size(153, 28);
            lblQuizType.TabIndex = 13;
            lblQuizType.Text = "Question Type:";
            lblQuizType.BackColor = Color.Transparent;
             
            // lblQuizOption
             
            lblQuizOption.AutoSize = true;
            lblQuizOption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblQuizOption.Location = new Point(22, 155);
            lblQuizOption.Name = "lblQuizOption";
            lblQuizOption.Size = new Size(173, 28);
            lblQuizOption.TabIndex = 14;
            lblQuizOption.Text = "Question Option:";
            lblQuizOption.BackColor = Color.Transparent;
             
            // QuizPoolPage
             
            BackgroundImage = Properties.Resources.GeographyQuizBackground;
            ClientSize = new Size(782, 453);
            Controls.Add(lblQuizOption);
            Controls.Add(lblQuizType);
            Controls.Add(lblQuizBank);
            Controls.Add(lblQuizInfo);
            Controls.Add(cboQuestionType);
            Controls.Add(txtQuestion);
            Controls.Add(panelMultipleChoice);
            Controls.Add(panelOpenEnded);
            Controls.Add(panelTrueFalse);
            Controls.Add(lstQuestions);
            Controls.Add(btnAdd);
            Controls.Add(btnEdit);
            Controls.Add(btnRemove);
            Controls.Add(btnCancel);
            Controls.Add(btnBackToHome);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "QuizPoolPage";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Question Pool";
            panelMultipleChoice.ResumeLayout(false);
            panelMultipleChoice.PerformLayout();
            panelOpenEnded.ResumeLayout(false);
            panelOpenEnded.PerformLayout();
            panelTrueFalse.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        // Declare controls as private fields
        private ComboBox cboQuestionType;
        private TextBox txtQuestion;
        private ListBox lstQuestions;
        private Panel panelMultipleChoice;
        private Panel panelOpenEnded;
        private Panel panelTrueFalse;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnRemove;
        private Button btnCancel;
        private TextBox optionTextBox1;
        private TextBox optionTextBox2;
        private TextBox optionTextBox3;
        private TextBox optionTextBox4;
        private CheckBox correctAnswerCheckBox1;
        private CheckBox correctAnswerCheckBox2;
        private CheckBox correctAnswerCheckBox3;
        private CheckBox correctAnswerCheckBox4;
        private TextBox txtAnswer;
        private TextBox txtAlternativeAnswers;
        private Label lblAlternative;
        private RadioButton rbTrue;
        private RadioButton rbFalse;
        private Button btnBackToHome;
        private Label lblQuizInfo;
        private Label lblQuizBank;
        private Label lblQuizType;
        private Label lblQuizOption;
    }
}