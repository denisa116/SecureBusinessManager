namespace SecureBusinessManager.Models
{
    public class AiAnalysisViewModel
    {
        public int TotalLogs { get; set; }

        public int UsersAnalyzed { get; set; }

        public int SuspectUsers { get; set; }

        public int AverageRiskScore { get; set; }

        public string AnalysisEngine { get; set; } = "Reguli interne";

        public List<UserRiskResult> Results { get; set; } = new List<UserRiskResult>();
    }
}