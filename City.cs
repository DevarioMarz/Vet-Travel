namespace Vet_Travel
{
    public class City
    {
        public string Name { get; set; } = "";
        public string Country { get; set; } = "";
        public string Currency { get; set; } = "";
        public int CostScore { get; set; }
        public int SafetyScore { get; set; }
        public int BeachScore { get; set; }
        public int RemoteWorkScore { get; set; }
        public int FreedomScore { get; set; }

        public int TotalScore
            
        {
            get
            {
                return CostScore + SafetyScore + BeachScore + RemoteWorkScore + FreedomScore;
            }
        }
        public string StarRating
        {
            get
            {
                if (TotalScore >= 40) return "⭐⭐⭐⭐⭐";
                else if (TotalScore >= 35) return "⭐⭐⭐⭐";
                else if (TotalScore >= 30) return "⭐⭐⭐";
                else if (TotalScore >= 25) return "⭐⭐";
                else return "⭐";
            }
        }
    }
}
