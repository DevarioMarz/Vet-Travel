namespace Vet_Travel
{
    public partial class Form1 : Form
    {
        List<City> cities = new List<City>();

        public Form1()
        {
            InitializeComponent();

            StyleDashboard();

            LoadCities();

            dgvCities.Columns["Name"].HeaderText = "City";
            dgvCities.Columns["Country"].HeaderText = "Country";
            dgvCities.Columns["Currency"].HeaderText = "Money";
            dgvCities.Columns["TotalScore"].HeaderText = "Score";
            dgvCities.Columns["StarRating"].HeaderText = "Rating";

            dgvCities.Columns["CostScore"].Visible = false;
            dgvCities.Columns["SafetyScore"].Visible = false;
            dgvCities.Columns["BeachScore"].Visible = false;
            dgvCities.Columns["RemoteWorkScore"].Visible = false;
            dgvCities.Columns["FreedomScore"].Visible = false;
        }
        private void StyleDashboard()
        {
            dgvCities.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvCities.BackgroundColor = Color.FromArgb(35, 45, 45);

            dgvCities.DefaultCellStyle.BackColor = Color.White;
            dgvCities.DefaultCellStyle.ForeColor = Color.Black;

            dgvCities.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dgvCities.ColumnHeadersDefaultCellStyle.BackColor =
                Color.Teal;

            dgvCities.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvCities.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvCities.EnableHeadersVisualStyles = false;

            dgvCities.RowTemplate.Height = 32;
        }

        private void LoadCities()
        {
            cities.Add(new City
            {
                Name = "Rio de Janeiro",
                Country = "Brazil",
                Currency = "BRL",
                CostScore = 7,
                SafetyScore = 5,
                BeachScore = 10,
                RemoteWorkScore = 8,
                FreedomScore = 9
            });

            cities.Add(new City
            {
                Name = "Lisbon",
                Country = "Portugal",
                Currency = "EUR",
                CostScore = 5,
                SafetyScore = 8,
                BeachScore = 7,
                RemoteWorkScore = 9,
                FreedomScore = 8
            });

            cities.Add(new City
            {
                Name = "Salvador",
                Country = "Brazil",
                Currency = "BRL",
                CostScore = 8,
                SafetyScore = 4,
                BeachScore = 10,
                RemoteWorkScore = 7,
                FreedomScore = 8
            });

            cities.Add(new City
            {
                Name = "Porto",
                Country = "Portugal",
                Currency = "EUR",
                CostScore = 6,
                SafetyScore = 9,
                BeachScore = 6,
                RemoteWorkScore = 9,
                FreedomScore = 8
            });

            cities.Add(new City
            {
                Name = "Praia",
                Country = "Cape Verde",
                Currency = "CVE",
                CostScore = 7,
                SafetyScore = 7,
                BeachScore = 9,
                RemoteWorkScore = 6,
                FreedomScore = 7
            });

            cities.Add(new City
            {
                Name = "Maputo",
                Country = "Mozambique",
                Currency = "MZN",
                CostScore = 8,
                SafetyScore = 5,
                BeachScore = 7,
                RemoteWorkScore = 6
            });

            cities.Add(new City
            {
                Name = "Florianopolis",
                Country = "Brazil",
                Currency = "BRL",
                CostScore = 7,
                SafetyScore = 8,
                BeachScore = 10,
                RemoteWorkScore = 9
            });
            cities.Add(new City
            {
                Name = "Luanda",
                Country = "Angola",
                Currency = "AOA",
                CostScore = 6,
                SafetyScore = 4,
                BeachScore = 8,
                RemoteWorkScore = 5
            });

            dgvCities.DataSource = null;
            dgvCities.DataSource = cities;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.ToLower();

            var filteredCities = cities.Where(city =>
                city.Name.ToLower().Contains(searchText) ||
                city.Country.ToLower().Contains(searchText) ||
                city.Currency.ToLower().Contains(searchText)
            ).ToList();

            dgvCities.DataSource = null;
            dgvCities.DataSource = filteredCities;
        }

        private void btnBestCities_Click(object sender, EventArgs e)
        {
            var sortedCities = cities
    .OrderByDescending(city => city.TotalScore)
    .ToList();

            dgvCities.DataSource = null;
            dgvCities.DataSource = sortedCities;
        }

        private void dgvCities_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCities.CurrentRow != null)
            {
                City selectedCity =
                    (City)dgvCities.CurrentRow.DataBoundItem;

                lblCityDetails.Text =
                    "🌍 City: " + selectedCity.Name + "\n\n" +

                    "Country: " + selectedCity.Country + "\n" +
                    "Currency: " + selectedCity.Currency + "\n\n" +

                    "⭐ Total Score: " + selectedCity.TotalScore + "\n" +
                    "🏆 Rating: " + selectedCity.StarRating + "\n\n" +

                    "🏖️ Beach Score: " + selectedCity.BeachScore + "\n" +
                    "🛡️ Safety Score: " + selectedCity.SafetyScore + "\n" +
                    "💻 Remote Work: " + selectedCity.RemoteWorkScore + "\n" +
                    "🕊️ Freedom Score: " + selectedCity.FreedomScore;
            }
        }

        private void btnQuiz_Click(object sender, EventArgs e)
        {
            QuizForm quiz = new QuizForm();
            quiz.Show();
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            var favoriteCities = cities
.Where(city => city.TotalScore >= 37)
.ToList();

            dgvCities.DataSource = null;
            dgvCities.DataSource = favoriteCities;

            lblCityDetails.Text = "Showing favorite cities!";
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            dgvCities.DataSource = null;
            dgvCities.DataSource = cities;
            lblCityDetails.Text = "Select a city to see details";
            txtSearch.Text = "";
        }
    }
}
    
    



