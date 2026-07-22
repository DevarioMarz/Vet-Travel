namespace Vet_Travel
{
    partial class QuizForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnAnswer1 = new Button();
            lblQuestion = new Label();
            btnAnswer2 = new Button();
            btnAnswer3 = new Button();
            btnAnswer4 = new Button();
            btnNext = new Button();
            SuspendLayout();
            // 
            // btnAnswer1
            // 
            btnAnswer1.Location = new Point(266, 179);
            btnAnswer1.Name = "btnAnswer1";
            btnAnswer1.Size = new Size(160, 29);
            btnAnswer1.TabIndex = 1;
            btnAnswer1.Text = "button1";
            btnAnswer1.UseVisualStyleBackColor = true;
            btnAnswer1.Click += btnAnswer1_Click;
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuestion.Location = new Point(221, 109);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(339, 46);
            lblQuestion.TabIndex = 0;
            lblQuestion.Text = "What matters most?";
            // 
            // btnAnswer2
            // 
            btnAnswer2.Location = new Point(266, 231);
            btnAnswer2.Name = "btnAnswer2";
            btnAnswer2.Size = new Size(160, 29);
            btnAnswer2.TabIndex = 2;
            btnAnswer2.Text = "button2";
            btnAnswer2.UseVisualStyleBackColor = true;
            btnAnswer2.Click += btnAnswer2_Click;
            // 
            // btnAnswer3
            // 
            btnAnswer3.Location = new Point(266, 278);
            btnAnswer3.Name = "btnAnswer3";
            btnAnswer3.Size = new Size(160, 29);
            btnAnswer3.TabIndex = 3;
            btnAnswer3.Text = "button3";
            btnAnswer3.UseVisualStyleBackColor = true;
            btnAnswer3.Click += btnAnswer3_Click;
            // 
            // btnAnswer4
            // 
            btnAnswer4.Location = new Point(266, 325);
            btnAnswer4.Name = "btnAnswer4";
            btnAnswer4.Size = new Size(160, 29);
            btnAnswer4.TabIndex = 4;
            btnAnswer4.Text = "button4";
            btnAnswer4.UseVisualStyleBackColor = true;
            btnAnswer4.Click += btnAnswer4_Click;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(266, 373);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(160, 29);
            btnNext.TabIndex = 5;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // QuizForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnNext);
            Controls.Add(btnAnswer4);
            Controls.Add(btnAnswer3);
            Controls.Add(btnAnswer2);
            Controls.Add(btnAnswer1);
            Controls.Add(lblQuestion);
            Name = "QuizForm";
            Text = "QuizForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAnswer1;
        private Label lblQuestion;
        private Button btnAnswer2;
        private Button btnAnswer3;
        private Button btnAnswer4;
        private Button btnNext;
    }
}