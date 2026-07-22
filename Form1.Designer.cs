namespace Vet_Travel
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            btnQuiz = new Button();
            btnAbout = new Button();
            btnDashboard = new Button();
            btnCompare = new Button();
            lblTitle = new Label();
            btnFavorites = new Button();
            btnBestCities = new Button();
            lblHeader = new Label();
            txtSearch = new TextBox();
            dgvCities = new DataGridView();
            lblSearch = new Label();
            lblCityDetails = new Label();
            pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCities).BeginInit();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.DarkSlateGray;
            pnlSidebar.Controls.Add(btnQuiz);
            pnlSidebar.Controls.Add(btnAbout);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(btnCompare);
            pnlSidebar.Controls.Add(lblTitle);
            pnlSidebar.Controls.Add(btnFavorites);
            pnlSidebar.Location = new Point(3, 71);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(250, 447);
            pnlSidebar.TabIndex = 0;
            // 
            // btnQuiz
            // 
            btnQuiz.BackColor = Color.Teal;
            btnQuiz.FlatStyle = FlatStyle.Flat;
            btnQuiz.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnQuiz.ForeColor = SystemColors.ButtonHighlight;
            btnQuiz.Location = new Point(28, 333);
            btnQuiz.Name = "btnQuiz";
            btnQuiz.Size = new Size(180, 45);
            btnQuiz.TabIndex = 5;
            btnQuiz.Text = "Quiz";
            btnQuiz.UseVisualStyleBackColor = false;
            btnQuiz.Click += btnQuiz_Click;
            // 
            // btnAbout
            // 
            btnAbout.BackColor = Color.Teal;
            btnAbout.FlatStyle = FlatStyle.Flat;
            btnAbout.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAbout.ForeColor = SystemColors.ButtonHighlight;
            btnAbout.Location = new Point(28, 267);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(180, 45);
            btnAbout.TabIndex = 4;
            btnAbout.Text = "About";
            btnAbout.UseVisualStyleBackColor = false;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.Teal;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = SystemColors.ButtonHighlight;
            btnDashboard.Location = new Point(32, 60);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(180, 45);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // btnCompare
            // 
            btnCompare.BackColor = Color.Teal;
            btnCompare.FlatStyle = FlatStyle.Flat;
            btnCompare.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCompare.ForeColor = SystemColors.ButtonHighlight;
            btnCompare.Location = new Point(28, 198);
            btnCompare.Name = "btnCompare";
            btnCompare.Size = new Size(180, 45);
            btnCompare.TabIndex = 3;
            btnCompare.Text = "Compare Cities";
            btnCompare.UseVisualStyleBackColor = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.ControlLightLight;
            lblTitle.Location = new Point(36, 2);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(176, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Vet Travel";
            // 
            // btnFavorites
            // 
            btnFavorites.BackColor = Color.Teal;
            btnFavorites.FlatStyle = FlatStyle.Flat;
            btnFavorites.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFavorites.ForeColor = SystemColors.ButtonHighlight;
            btnFavorites.Location = new Point(28, 129);
            btnFavorites.Name = "btnFavorites";
            btnFavorites.Size = new Size(180, 45);
            btnFavorites.TabIndex = 2;
            btnFavorites.Text = "Favorites";
            btnFavorites.UseVisualStyleBackColor = false;
            btnFavorites.Click += btnFavorites_Click;
            // 
            // btnBestCities
            // 
            btnBestCities.BackColor = Color.Teal;
            btnBestCities.FlatStyle = FlatStyle.Flat;
            btnBestCities.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBestCities.ForeColor = SystemColors.ButtonHighlight;
            btnBestCities.Location = new Point(631, 71);
            btnBestCities.Name = "btnBestCities";
            btnBestCities.Size = new Size(120, 35);
            btnBestCities.TabIndex = 5;
            btnBestCities.Text = "Best Cities";
            btnBestCities.UseVisualStyleBackColor = false;
            btnBestCities.Click += btnBestCities_Click;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeader.Location = new Point(291, 9);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(642, 46);
            lblHeader.TabIndex = 1;
            lblHeader.Text = "Portuguese-Speaking Cities Dashboard";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(359, 73);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(250, 27);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dgvCities
            // 
            dgvCities.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCities.Location = new Point(259, 121);
            dgvCities.Name = "dgvCities";
            dgvCities.RowHeadersWidth = 51;
            dgvCities.Size = new Size(600, 400);
            dgvCities.TabIndex = 3;
            dgvCities.SelectionChanged += dgvCities_SelectionChanged;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(259, 80);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(85, 20);
            lblSearch.TabIndex = 4;
            lblSearch.Text = "Search City:";
            // 
            // lblCityDetails
            // 
            lblCityDetails.BackColor = SystemColors.ButtonHighlight;
            lblCityDetails.BorderStyle = BorderStyle.FixedSingle;
            lblCityDetails.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCityDetails.Location = new Point(878, 118);
            lblCityDetails.Name = "lblCityDetails";
            lblCityDetails.Size = new Size(250, 400);
            lblCityDetails.TabIndex = 6;
            lblCityDetails.Text = "Select a city to see details";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(1182, 653);
            Controls.Add(lblCityDetails);
            Controls.Add(btnBestCities);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblHeader);
            Controls.Add(pnlSidebar);
            Controls.Add(dgvCities);
            Name = "Form1";
            Text = "Form1";
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCities).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblTitle;
        private Button btnDashboard;
        private Button btnFavorites;
        private Button btnCompare;
        private Button btnAbout;
        private Label lblHeader;
        private TextBox txtSearch;
        private DataGridView dgvCities;
        private Label lblSearch;
        private Button btnBestCities;
        private Label lblCityDetails;
        private Button btnQuiz;
    }
}
