using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GeographyQuiz
{
    public partial class QuizPoolPage : Form
    {
        private readonly IQuizManager quizManager;
        private Question currentQuestion;

        public QuizPoolPage(IQuizManager manager)
        {
            InitializeComponent();
            quizManager = manager ?? throw new ArgumentNullException(nameof(manager));

            LoadQuestions();
        }

        private void CboQuestionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePanelVisibility();
        }

        private void UpdatePanelVisibility()
        {
            // Hide all panels first
            panelMultipleChoice.Visible = false;
            panelOpenEnded.Visible = false;
            panelTrueFalse.Visible = false;
        
            // Show only the appropriate panel based on the selected question type
            switch (cboQuestionType.SelectedIndex)
            {
                case 0: // Multiple Choice
                    panelMultipleChoice.Visible = true;
                    break;
                case 1: // Open Ended
                    panelOpenEnded.Visible = true;
                    break;
                case 2: // True/False
                    panelTrueFalse.Visible = true;
                    break;
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtQuestion.Text))
                {
                    ShowWarning("Please enter a question text.");
                    return;
                }

                var question = CreateQuestion();
                if (question != null)
                {
                    quizManager.AddQuestion(question);
                    ClearForm();
                    LoadQuestions();
                    ShowSuccess("Question added successfully!");
                }
            }
            catch (Exception ex)
            {
                ShowError("Error adding question", ex);
            }
        }

        private Question CreateQuestion()
        {
            string questionText = txtQuestion.Text.Trim();

            return cboQuestionType.SelectedIndex switch
            {
                0 => CreateMultipleChoiceQuestion(questionText),
                1 => CreateOpenEndedQuestion(questionText),
                2 => CreateTrueFalseQuestion(questionText),
                _ => throw new ArgumentException("Invalid question type")
            };
        }

        private Question CreateMultipleChoiceQuestion(string questionText)
        {
            var options = new[] { optionTextBox1, optionTextBox2, optionTextBox3, optionTextBox4 }
                .Select(tb => tb.Text.Trim())
                .ToList();

            int correctIndex = Array.FindIndex(
                new[] { correctAnswerCheckBox1, correctAnswerCheckBox2, correctAnswerCheckBox3, correctAnswerCheckBox4 }, 
                cb => cb.Checked);
            
            if (options.Any(string.IsNullOrWhiteSpace))
                throw new ArgumentException("All options must be filled");

            if (correctIndex == -1)
                throw new ArgumentException("Please select a correct answer");

            return new MultipleChoiceQuestion
            {
                Text = questionText,
                Options = options,
                CorrectAnswerIndex = correctIndex
            };
        }

        private Question CreateOpenEndedQuestion(string questionText)
        {
            if (string.IsNullOrWhiteSpace(txtAnswer.Text))
                throw new ArgumentException("Please enter at least one correct answer");

            var answers = new List<string> { txtAnswer.Text.Trim() };
            
            if (!string.IsNullOrWhiteSpace(txtAlternativeAnswers.Text))
            {
                answers.AddRange(txtAlternativeAnswers.Text
                    .Split(',')
                    .Select(a => a.Trim())
                    .Where(a => !string.IsNullOrWhiteSpace(a)));
            }

            return new OpenEndedQuestion
            {
                Text = questionText,
                AcceptableAnswers = answers
            };
        }

        private Question CreateTrueFalseQuestion(string questionText)
        {
            if (!rbTrue.Checked && !rbFalse.Checked)
                throw new ArgumentException("Please select either True or False");

            return new TrueFalseQuestion
            {
                Text = questionText,
                CorrectAnswer = rbTrue.Checked
            };
        }

        private void LoadQuestions()
        {
            lstQuestions.Items.Clear();
            for (int i = 1; i <= quizManager.QuestionCount; i++)
            {
                var question = quizManager.GetQuestion(i);
                lstQuestions.Items.Add($"Question {i}: {question.Text}");
            }
        }

        private void LstQuestions_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnEdit.Enabled = lstQuestions.SelectedIndex != -1;
            btnRemove.Enabled = lstQuestions.SelectedIndex != -1;
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                // If we're in edit mode (button text is "Update")
                if (btnEdit.Text == "Update")
                {
                    if (string.IsNullOrWhiteSpace(txtQuestion.Text))
                    {
                        ShowWarning("Please enter a question text.");
                        return;
                    }

                    var question = CreateQuestion();
                    if (question != null)
                    {
                        quizManager.UpdateQuestion(currentQuestion.Id, question);
                        currentQuestion = null;
                
                        // Reset UI state
                        btnEdit.Text = "Edit";
                        btnCancel.Visible = false;
                        btnAdd.Enabled = true;
                        lstQuestions.Enabled = true;
                
                        ClearForm();
                        LoadQuestions();
                        ShowSuccess("Question updated successfully!");
                    }
                }
                // If we're starting edit mode
                else
                {
                    if (lstQuestions.SelectedIndex == -1)
                    {
                        ShowWarning("Please select a question to edit.");
                        return;
                    }

                    currentQuestion = quizManager.GetQuestion(lstQuestions.SelectedIndex + 1);
                    LoadQuestionForEditing(currentQuestion);
                    btnEdit.Text = "Update";
                    btnCancel.Visible = true;
                    btnAdd.Enabled = false;
                    lstQuestions.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                ShowError("Error editing question", ex);
            }
        }

        private void LoadQuestionForEditing(Question question)
        {
            txtQuestion.Text = question.Text;

            switch (question)
            {
                case MultipleChoiceQuestion mcq:
                    cboQuestionType.SelectedIndex = 0;
                    if (mcq.Options.Count >= 1) optionTextBox1.Text = mcq.Options[0];
                    if (mcq.Options.Count >= 2) optionTextBox2.Text = mcq.Options[1];
                    if (mcq.Options.Count >= 3) optionTextBox3.Text = mcq.Options[2];
                    if (mcq.Options.Count >= 4) optionTextBox4.Text = mcq.Options[3];
    
                    correctAnswerCheckBox1.Checked = (mcq.CorrectAnswerIndex == 0);
                    correctAnswerCheckBox2.Checked = (mcq.CorrectAnswerIndex == 1);
                    correctAnswerCheckBox3.Checked = (mcq.CorrectAnswerIndex == 2);
                    correctAnswerCheckBox4.Checked = (mcq.CorrectAnswerIndex == 3);
                    break;

                case OpenEndedQuestion oeq:
                    cboQuestionType.SelectedIndex = 1;
                    txtAnswer.Text = oeq.AcceptableAnswers.First();
                    if (oeq.AcceptableAnswers.Count > 1)
                    {
                        txtAlternativeAnswers.Text = string.Join(", ", 
                            oeq.AcceptableAnswers.Skip(1));
                    }
                    break;

                case TrueFalseQuestion tfq:
                    cboQuestionType.SelectedIndex = 2;
                    rbTrue.Checked = tfq.CorrectAnswer;
                    rbFalse.Checked = !tfq.CorrectAnswer;
                    break;
            }
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstQuestions.SelectedIndex == -1)
                {
                    ShowWarning("Please select a question to remove.");
                    return;
                }

                if (ShowConfirmation("Are you sure you want to remove this question?"))
                {
                    quizManager.RemoveQuestion(lstQuestions.SelectedIndex + 1);
                    LoadQuestions();
                    ShowSuccess("Question removed successfully!");
                }
            }
            catch (Exception ex)
            {
                ShowError("Error removing question", ex);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
            currentQuestion = null;
            btnCancel.Visible = false;
            btnAdd.Enabled = true;
            btnEdit.Text = "Edit";
            lstQuestions.Enabled = true;
        }
        
        private void BtnBackToHome_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CorrectAnswer_CheckedChanged(object sender, EventArgs e)
        {
            var selectedCheckBox = (CheckBox)sender;
            if (selectedCheckBox.Checked)
            {
                if (selectedCheckBox != correctAnswerCheckBox1) correctAnswerCheckBox1.Checked = false;
                if (selectedCheckBox != correctAnswerCheckBox2) correctAnswerCheckBox2.Checked = false;
                if (selectedCheckBox != correctAnswerCheckBox3) correctAnswerCheckBox3.Checked = false;
                if (selectedCheckBox != correctAnswerCheckBox4) correctAnswerCheckBox4.Checked = false;
            }
        }

        private void ClearForm()
        {
            txtQuestion.Clear();
    
            // Clear multiple choice options
            optionTextBox1.Clear();
            optionTextBox2.Clear();
            optionTextBox3.Clear();
            optionTextBox4.Clear();
    
            // Clear checkboxes
            correctAnswerCheckBox1.Checked = false;
            correctAnswerCheckBox2.Checked = false;
            correctAnswerCheckBox3.Checked = false;
            correctAnswerCheckBox4.Checked = false;
    
            // Clear other controls
            txtAnswer.Clear();
            txtAlternativeAnswers.Clear();
            rbTrue.Checked = false;
            rbFalse.Checked = false;
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "Warning", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowError(string message, Exception ex)
        {
            MessageBox.Show($"{message}: {ex.Message}", "Error", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ShowSuccess(string message)
        {
            MessageBox.Show(message, "Success", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool ShowConfirmation(string message)
        {
            return MessageBox.Show(message, "Confirm", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}