namespace SecureBusinessManager.Models
{
    public class UserRiskResult
    {
        public string Username { get; set; } = string.Empty;

        public int TotalEvents { get; set; }

        public int FailedLogins { get; set; }

        public int HighRiskEvents { get; set; }

        public int MediumRiskEvents { get; set; }

        public int RiskScore { get; set; }

        public string Classification { get; set; } = "Normal";
    }
}