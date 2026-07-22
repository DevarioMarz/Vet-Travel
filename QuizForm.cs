using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Vet_Travel
{
    public partial class QuizForm : Form
    {
        public QuizForm()
        {
            InitializeComponent();
            lblQuestion.Text = questions[0];
            LoadAnswers();
        }
        int questionNumber = 0;

        int beachScore = 0;
        int safetyScore = 0;
        int budgetScore = 0;
        int remoteScore = 0;
        int socialScore = 0;

        string[] questions =
        {
    "What matters most to you?",
    "What is your monthly budget?",
    "What lifestyle sounds best?",
    "How important is safety?",
    "How important is remote work?"
};

        private void btnNext_Click(object sender, EventArgs e)
        {
            questionNumber++;

            if (questionNumber < questions.Length)
            {
                lblQuestion.Text = questions[questionNumber];
                LoadAnswers();
            }
            else
            {
                lblQuestion.Text = "Your best match is Lisbon, Portugal!";
                btnAnswer1.Visible = false;
                btnAnswer2.Visible = false;
                btnAnswer3.Visible = false;
                btnAnswer4.Visible = false;
                btnNext.Visible = false;
            }
        }
        private void LoadAnswers()
        {
            if (questionNumber == 0)
            {
                btnAnswer1.Text = "Beach life";
                btnAnswer2.Text = "Safety";
                btnAnswer3.Text = "Low cost";
                btnAnswer4.Text = "Remote work";
            }
            else if (questionNumber == 1)
            {
                btnAnswer1.Text = "Under $1,500";
                btnAnswer2.Text = "$1,500 - $2,500";
                btnAnswer3.Text = "$2,500+";
                btnAnswer4.Text = "I am flexible";
            }
            else if (questionNumber == 2)
            {
                btnAnswer1.Text = "Tropical beach";
                btnAnswer2.Text = "European city";
                btnAnswer3.Text = "Party/social";
                btnAnswer4.Text = "Peaceful/quiet";
            }
            else if (questionNumber == 3)
            {
                btnAnswer1.Text = "Very important";
                btnAnswer2.Text = "Somewhat important";
                btnAnswer3.Text = "I am flexible";
                btnAnswer4.Text = "Not important";
            }
            else if (questionNumber == 4)
            {
                btnAnswer1.Text = "Very important";
                btnAnswer2.Text = "Somewhat important";
                btnAnswer3.Text = "Not important";
                btnAnswer4.Text = "I am flexible";
            }
        }

        private void btnAnswer1_Click(object sender, EventArgs e)
        {
            questionNumber++;

            if (questionNumber < questions.Length)
            {
                lblQuestion.Text = questions[questionNumber];
                LoadAnswers();
            }
            else
            {
                lblQuestion.Text = "Best Match: Brazil 🇧🇷";
            }
        }

        private void btnAnswer2_Click(object sender, EventArgs e)
        {
            questionNumber++;

            if (questionNumber < questions.Length)
            {
                lblQuestion.Text = questions[questionNumber];
                LoadAnswers();
            }
            else
            {
                lblQuestion.Text = "Best Match Portugual";
            }

        }

        private void btnAnswer3_Click(object sender, EventArgs e)
        {
            questionNumber++;

            if (questionNumber < questions.Length)
            {
                lblQuestion.Text = questions[questionNumber];
                LoadAnswers();
            }
            else
            {
                lblQuestion.Text = "Best Match: Cape Verde 🇨🇻";
            }
        }

        private void btnAnswer4_Click(object sender, EventArgs e)
        {
            questionNumber++;

            if (questionNumber < questions.Length)
            {
                lblQuestion.Text = questions[questionNumber];
                LoadAnswers();
            }
            else
            {
                lblQuestion.Text = "Best Match: Mozambique 🇲🇿";
            }
        }
    }
}
