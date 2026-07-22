namespace Vet_Travel
{
    partial class WelcomeForm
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
            lblWelcomeTitle = new Label();
            lblSubtitle = new Label();
            btnEnterDashboard = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblWelcomeTitle
            // 
            lblWelcomeTitle.AutoSize = true;
            lblWelcomeTitle.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcomeTitle.ForeColor = SystemColors.ButtonHighlight;
            lblWelcomeTitle.Location = new Point(142, 146);
            lblWelcomeTitle.Name = "lblWelcomeTitle";
            lblWelcomeTitle.Size = new Size(310, 81);
            lblWelcomeTitle.TabIndex = 0;
            lblWelcomeTitle.Text = "Vet Travel";
            lblWelcomeTitle.Click += lblWelcomeTitle_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = SystemColors.ButtonHighlight;
            lblSubtitle.Location = new Point(120, 237);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(390, 38);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Find your next chapter abroad";
            // 
            // btnEnterDashboard
            // 
            btnEnterDashboard.BackColor = Color.Teal;
            btnEnterDashboard.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnterDashboard.Location = new Point(194, 288);
            btnEnterDashboard.Name = "btnEnterDashboard";
            btnEnterDashboard.Size = new Size(200, 50);
            btnEnterDashboard.TabIndex = 2;
            btnEnterDashboard.Text = "Enter Dashboard";
            btnEnterDashboard.UseVisualStyleBackColor = false;
            btnEnterDashboard.Click += btnEnterDashboard_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = Properties.Resources._344da972_f3dd_4e0c_9f50_7b123c474dff;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1023, 553);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // WelcomeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(1023, 553);
            Controls.Add(btnEnterDashboard);
            Controls.Add(lblSubtitle);
            Controls.Add(lblWelcomeTitle);
            Controls.Add(pictureBox1);
            Name = "WelcomeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Vet Travel";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcomeTitle;
        private Label lblSubtitle;
        private Button btnEnterDashboard;
        private PictureBox pictureBox1;
    }
}