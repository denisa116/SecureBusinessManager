namespace SecureBusinessManager.Models
{
    public class DashboardViewModel
    {
        public int ClientsCount { get; set; }

        public int InvoicesCount { get; set; }

        public int TransactionsCount { get; set; }

        public int HighRiskLogsCount { get; set; }

        public decimal MonthlyIncome { get; set; }

        public decimal PendingInvoicesValue { get; set; }

        public List<SecurityLog> RecentSecurityLogs { get; set; } = new List<SecurityLog>();
    }
}