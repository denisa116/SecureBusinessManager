using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SecureBusinessManager.Data;
using SecureBusinessManager.Models;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace SecureBusinessManager.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext context;

        public HomeController(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<IActionResult> Index()
        {
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            var dashboard = new DashboardViewModel
            {
                ClientsCount = await context.Clients.CountAsync(),
                InvoicesCount = await context.Invoices.CountAsync(),
                TransactionsCount = await context.Transactions.CountAsync(),
                HighRiskLogsCount = await context.SecurityLogs.CountAsync(log => log.RiskLevel == "Ridicat"),

                MonthlyIncome = await context.Transactions
                    .Where(transaction =>
                        transaction.Type == "Încasare" &&
                        transaction.Status == "Confirmată" &&
                        transaction.TransactionDate.Month == currentMonth &&
                        transaction.TransactionDate.Year == currentYear)
                    .SumAsync(transaction => transaction.Amount),

                PendingInvoicesValue = await context.Invoices
                    .Where(invoice => invoice.Status == "În așteptare" || invoice.Status == "Restantă")
                    .SumAsync(invoice => invoice.Amount),

                RecentSecurityLogs = await context.SecurityLogs
                    .OrderByDescending(log => log.CreatedAt)
                    .Take(4)
                    .ToListAsync()
            };

            return View(dashboard);
        }

        public async Task<IActionResult> Clients()
        {
            var clients = await context.Clients
                .OrderByDescending(client => client.CreatedAt)
                .ToListAsync();

            return View(clients);
        }

        public async Task<IActionResult> ClientDetails(int id)
        {
            var client = await context.Clients.FindAsync(id);

            if (client == null)
            {
                return NotFound();
            }

            return View(client);
        }

        public IActionResult CreateClient()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateClient(Client client)
        {
            if (!ModelState.IsValid)
            {
                return View(client);
            }

            client.CreatedAt = DateTime.Now;

            context.Clients.Add(client);
            await context.SaveChangesAsync();

            await AddSecurityLog(
                "system.admin",
                "Client creat",
                $"A fost adăugat clientul {client.Name}.",
                "Scăzut"
            );

            return RedirectToAction(nameof(Clients));
        }

        public async Task<IActionResult> EditClient(int id)
        {
            var client = await context.Clients.FindAsync(id);

            if (client == null)
            {
                return NotFound();
            }

            return View(client);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditClient(Client client)
        {
            if (!ModelState.IsValid)
            {
                return View(client);
            }

            var existingClient = await context.Clients.FindAsync(client.Id);

            if (existingClient == null)
            {
                return NotFound();
            }

            existingClient.Name = client.Name;
            existingClient.Email = client.Email;
            existingClient.Phone = client.Phone;
            existingClient.Status = client.Status;
            existingClient.ContractValue = client.ContractValue;

            await context.SaveChangesAsync();

            await AddSecurityLog(
                "system.admin",
                "Client editat",
                $"Au fost modificate datele clientului {existingClient.Name}.",
                "Mediu"
            );

            return RedirectToAction(nameof(Clients));
        }

        public async Task<IActionResult> DeleteClient(int id)
        {
            var client = await context.Clients.FindAsync(id);

            if (client == null)
            {
                return NotFound();
            }

            return View(client);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDeleteClient(int id)
        {
            var client = await context.Clients.FindAsync(id);

            if (client == null)
            {
                return NotFound();
            }

            var clientName = client.Name;

            context.Clients.Remove(client);
            await context.SaveChangesAsync();

            await AddSecurityLog(
                "system.admin",
                "Client șters",
                $"Clientul {clientName} a fost eliminat din baza de date.",
                "Ridicat"
            );

            return RedirectToAction(nameof(Clients));
        }

        public async Task<IActionResult> Invoices()
        {
            var invoices = await context.Invoices
                .Include(invoice => invoice.Client)
                .OrderByDescending(invoice => invoice.IssueDate)
                .ToListAsync();

            return View(invoices);
        }

        public async Task<IActionResult> InvoiceDetails(int id)
        {
            var invoice = await context.Invoices
                .Include(invoice => invoice.Client)
                .FirstOrDefaultAsync(invoice => invoice.Id == id);

            if (invoice == null)
            {
                return NotFound();
            }

            return View(invoice);
        }

        public async Task<IActionResult> CreateInvoice()
        {
            await LoadClientsList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateInvoice(Invoice invoice)
        {
            if (!ModelState.IsValid)
            {
                await LoadClientsList();
                return View(invoice);
            }

            context.Invoices.Add(invoice);
            await context.SaveChangesAsync();

            await AddSecurityLog(
                "system.admin",
                "Factură creată",
                $"A fost creată factura {invoice.InvoiceNumber} cu valoarea de {invoice.Amount:N2} RON.",
                "Scăzut"
            );

            return RedirectToAction(nameof(Invoices));
        }

        public async Task<IActionResult> EditInvoice(int id)
        {
            var invoice = await context.Invoices.FindAsync(id);

            if (invoice == null)
            {
                return NotFound();
            }

            await LoadClientsList();

            return View(invoice);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditInvoice(Invoice invoice)
        {
            if (!ModelState.IsValid)
            {
                await LoadClientsList();
                return View(invoice);
            }

            var existingInvoice = await context.Invoices.FindAsync(invoice.Id);

            if (existingInvoice == null)
            {
                return NotFound();
            }

            existingInvoice.InvoiceNumber = invoice.InvoiceNumber;
            existingInvoice.ClientId = invoice.ClientId;
            existingInvoice.IssueDate = invoice.IssueDate;
            existingInvoice.DueDate = invoice.DueDate;
            existingInvoice.Amount = invoice.Amount;
            existingInvoice.Status = invoice.Status;
            existingInvoice.Description = invoice.Description;

            await context.SaveChangesAsync();

            await AddSecurityLog(
                "system.admin",
                "Factură editată",
                $"Factura {existingInvoice.InvoiceNumber} a fost modificată.",
                "Mediu"
            );

            return RedirectToAction(nameof(Invoices));
        }

        public async Task<IActionResult> DeleteInvoice(int id)
        {
            var invoice = await context.Invoices
                .Include(invoice => invoice.Client)
                .FirstOrDefaultAsync(invoice => invoice.Id == id);

            if (invoice == null)
            {
                return NotFound();
            }

            return View(invoice);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDeleteInvoice(int id)
        {
            var invoice = await context.Invoices.FindAsync(id);

            if (invoice == null)
            {
                return NotFound();
            }

            var invoiceNumber = invoice.InvoiceNumber;

            context.Invoices.Remove(invoice);
            await context.SaveChangesAsync();

            await AddSecurityLog(
                "system.admin",
                "Factură ștearsă",
                $"Factura {invoiceNumber} a fost ștearsă din baza de date.",
                "Ridicat"
            );

            return RedirectToAction(nameof(Invoices));
        }

        public async Task<IActionResult> Transactions()
        {
            var transactions = await context.Transactions
                .Include(transaction => transaction.Client)
                .OrderByDescending(transaction => transaction.TransactionDate)
                .ToListAsync();

            return View(transactions);
        }

        public async Task<IActionResult> CreateTransaction()
        {
            await LoadClientsList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTransaction(Transaction transaction)
        {
            if (!ModelState.IsValid)
            {
                await LoadClientsList();
                return View(transaction);
            }

            context.Transactions.Add(transaction);
            await context.SaveChangesAsync();

            await AddSecurityLog(
                "system.admin",
                "Tranzacție creată",
                $"A fost creată o tranzacție de tip {transaction.Type} cu valoarea de {transaction.Amount:N2} RON.",
                "Scăzut"
            );

            return RedirectToAction(nameof(Transactions));
        }

        public async Task<IActionResult> TransactionDetails(int id)
        {
            var transaction = await context.Transactions
                .Include(transaction => transaction.Client)
                .FirstOrDefaultAsync(transaction => transaction.Id == id);

            if (transaction == null)
            {
                return NotFound();
            }

            return View(transaction);
        }

        public async Task<IActionResult> EditTransaction(int id)
        {
            var transaction = await context.Transactions.FindAsync(id);

            if (transaction == null)
            {
                return NotFound();
            }

            await LoadClientsList();

            return View(transaction);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTransaction(Transaction transaction)
        {
            if (!ModelState.IsValid)
            {
                await LoadClientsList();
                return View(transaction);
            }

            var existingTransaction = await context.Transactions.FindAsync(transaction.Id);

            if (existingTransaction == null)
            {
                return NotFound();
            }

            existingTransaction.ClientId = transaction.ClientId;
            existingTransaction.Type = transaction.Type;
            existingTransaction.Amount = transaction.Amount;
            existingTransaction.TransactionDate = transaction.TransactionDate;
            existingTransaction.Status = transaction.Status;
            existingTransaction.Description = transaction.Description;

            await context.SaveChangesAsync();

            await AddSecurityLog(
                "system.admin",
                "Tranzacție editată",
                $"Tranzacția de tip {existingTransaction.Type} cu valoarea de {existingTransaction.Amount:N2} RON a fost modificată.",
                "Mediu"
            );

            return RedirectToAction(nameof(Transactions));
        }

        public async Task<IActionResult> DeleteTransaction(int id)
        {
            var transaction = await context.Transactions
                .Include(transaction => transaction.Client)
                .FirstOrDefaultAsync(transaction => transaction.Id == id);

            if (transaction == null)
            {
                return NotFound();
            }

            return View(transaction);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDeleteTransaction(int id)
        {
            var transaction = await context.Transactions.FindAsync(id);

            if (transaction == null)
            {
                return NotFound();
            }

            var transactionType = transaction.Type;
            var transactionAmount = transaction.Amount;

            context.Transactions.Remove(transaction);
            await context.SaveChangesAsync();

            await AddSecurityLog(
                "system.admin",
                "Tranzacție ștearsă",
                $"Tranzacția de tip {transactionType} cu valoarea de {transactionAmount:N2} RON a fost ștearsă.",
                "Ridicat"
            );

            return RedirectToAction(nameof(Transactions));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Users()
        {
            var users = await context.AppUsers
                .OrderByDescending(user => user.CreatedAt)
                .ToListAsync();

            await AddSecurityLog(
                "system.admin",
                "Acces administrare utilizatori",
                "Administratorul a accesat pagina de administrare a utilizatorilor.",
                "Scăzut"
            );

            return View(users);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(int id)
        {
            var user = await context.AppUsers.FindAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            if (user.Username == User.Identity?.Name)
            {
                TempData["UserMessage"] = "Nu îți poți bloca propriul cont.";
                return RedirectToAction(nameof(Users));
            }

            user.IsActive = !user.IsActive;

            if (user.IsActive)
            {
                user.FailedLoginAttempts = 0;
                user.LastFailedLoginAt = null;
            }

            await context.SaveChangesAsync();

            await AddSecurityLog(
                "system.admin",
                user.IsActive ? "Utilizator deblocat" : "Utilizator blocat",
                user.IsActive
                    ? $"Contul utilizatorului {user.Username} a fost deblocat."
                    : $"Contul utilizatorului {user.Username} a fost blocat.",
                user.IsActive ? "Mediu" : "Ridicat"
            );

            TempData["UserMessage"] = user.IsActive
                ? $"Utilizatorul {user.Username} a fost deblocat."
                : $"Utilizatorul {user.Username} a fost blocat.";

            return RedirectToAction(nameof(Users));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Security(string riskLevel = "Toate")
        {
            await AddSecurityLog(
                "system.admin",
                "Acces pagină securitate",
                "Administratorul a accesat panoul de monitorizare securitate.",
                "Scăzut"
            );

            var logsQuery = context.SecurityLogs.AsQueryable();

            if (riskLevel != "Toate")
            {
                logsQuery = logsQuery.Where(log => log.RiskLevel == riskLevel);
            }

            var logs = await logsQuery
                .OrderByDescending(log => log.CreatedAt)
                .ToListAsync();

            ViewBag.SelectedRiskLevel = riskLevel;

            return View(logs);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ExportSecurityReport(string riskLevel = "Toate")
        {
            var logsQuery = context.SecurityLogs.AsQueryable();

            if (riskLevel != "Toate")
            {
                logsQuery = logsQuery.Where(log => log.RiskLevel == riskLevel);
            }

            var logs = await logsQuery
                .OrderByDescending(log => log.CreatedAt)
                .ToListAsync();

            var csv = new StringBuilder();

            csv.AppendLine("Utilizator;Eveniment;Descriere;Adresa IP;Nivel risc;Data eveniment");

            foreach (var log in logs)
            {
                csv.AppendLine(
                    $"{CleanCsvValue(log.Username)};" +
                    $"{CleanCsvValue(log.EventType)};" +
                    $"{CleanCsvValue(log.Description)};" +
                    $"{CleanCsvValue(log.IpAddress)};" +
                    $"{CleanCsvValue(log.RiskLevel)};" +
                    $"{log.CreatedAt:dd.MM.yyyy HH:mm}"
                );
            }

            await AddSecurityLog(
                "system.admin",
                "Raport securitate exportat",
                $"Administratorul a exportat raportul de securitate pentru filtrul {riskLevel}.",
                "Scăzut"
            );

            var bytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(csv.ToString()))
                .ToArray();

            var fileName = $"raport_securitate_{riskLevel}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            return File(bytes, "text/csv; charset=utf-8", fileName);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CleanOldSystemLogs()
        {
            var oldLogs = await context.SecurityLogs
                .Where(log => log.Username == "system.admin")
                .ToListAsync();

            if (oldLogs.Any())
            {
                context.SecurityLogs.RemoveRange(oldLogs);
                await context.SaveChangesAsync();
            }

            await AddSecurityLog(
                "system.admin",
                "Loguri vechi curățate",
                $"Administratorul a șters {oldLogs.Count} loguri vechi generate înainte de autentificarea reală.",
                "Mediu"
            );

            TempData["SecurityMessage"] = oldLogs.Any()
                ? $"Au fost șterse {oldLogs.Count} loguri vechi."
                : "Nu au fost găsite loguri vechi pentru curățare.";

            return RedirectToAction(nameof(Security));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SimulateSecurityIncident()
        {
            var username = "user";

            await AddSecurityLogForSpecificUser(
                username,
                "Login eșuat",
                "A fost detectată o încercare de autentificare nereușită.",
                "Mediu"
            );

            await AddSecurityLogForSpecificUser(
                username,
                "Login eșuat",
                "A fost detectată o a doua încercare de autentificare nereușită.",
                "Mediu"
            );

            await AddSecurityLogForSpecificUser(
                username,
                "Login eșuat",
                "A fost detectată o a treia încercare de autentificare nereușită.",
                "Mediu"
            );

            await AddSecurityLogForSpecificUser(
                username,
                "Tentativă acces neautorizat",
                "Utilizatorul a încercat să acceseze o zonă protejată a aplicației.",
                "Ridicat"
            );

            await AddSecurityLogForSpecificUser(
                username,
                "Scenariu comportamental suspect",
                "Sistemul a generat un scenariu de comportament anormal pentru evaluarea mecanismului de detecție.",
                "Ridicat"
            );

            return RedirectToAction(nameof(Security));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AiAnalysis()
        {
            var logs = await context.SecurityLogs
                .OrderByDescending(log => log.CreatedAt)
                .ToListAsync();

            var aiResult = await RunPythonAiAnalysis(logs);
            var results = aiResult.Results;

            var model = new AiAnalysisViewModel
            {
                TotalLogs = logs.Count,
                UsersAnalyzed = results.Count,
                SuspectUsers = results.Count(result => result.Classification == "Suspect"),
                AverageRiskScore = results.Any() ? Convert.ToInt32(results.Average(result => result.RiskScore)) : 0,
                AnalysisEngine = aiResult.Engine,
                Results = results
            };

            await AddSecurityLog(
                "system.admin",
                "Analiză AI accesată",
                "Administratorul a accesat modulul de analiză comportamentală.",
                "Scăzut"
            );

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ExportAiReport()
        {
            var logs = await context.SecurityLogs
                .OrderByDescending(log => log.CreatedAt)
                .ToListAsync();

            var aiResult = await RunPythonAiAnalysis(logs);
            var results = aiResult.Results;

            var csv = new StringBuilder();

            csv.AppendLine("Utilizator;Evenimente totale;Loginuri esuate;Risc ridicat;Risc mediu;Scor risc;Clasificare");

            foreach (var result in results)
            {
                csv.AppendLine(
                    $"{CleanCsvValue(result.Username)};" +
                    $"{result.TotalEvents};" +
                    $"{result.FailedLogins};" +
                    $"{result.HighRiskEvents};" +
                    $"{result.MediumRiskEvents};" +
                    $"{result.RiskScore};" +
                    $"{CleanCsvValue(result.Classification)}"
                );
            }

            await AddSecurityLog(
                "system.admin",
                "Raport AI exportat",
                "Administratorul a exportat raportul de analiză comportamentală.",
                "Scăzut"
            );

            var bytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(csv.ToString()))
                .ToArray();

            var fileName = $"raport_ai_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            return File(bytes, "text/csv; charset=utf-8", fileName);
        }

        private async Task<(List<UserRiskResult> Results, string Engine)> RunPythonAiAnalysis(List<SecurityLog> logs)
        {
            try
            {
                var scriptPath = Path.Combine(Directory.GetCurrentDirectory(), "AiModule", "analyze_security_logs.py");

                if (!System.IO.File.Exists(scriptPath))
                {
                    return (CalculateRiskInCSharp(logs), "Reguli interne");
                }

                var input = JsonSerializer.Serialize(logs.Select(log => new
                {
                    log.Username,
                    log.EventType,
                    log.RiskLevel,
                    CreatedAt = log.CreatedAt.ToString("O")
                }));

                var processInfo = new ProcessStartInfo
                {
                    FileName = "python",
                    Arguments = $"\"{scriptPath}\"",
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = new Process
                {
                    StartInfo = processInfo
                };

                process.Start();

                await process.StandardInput.WriteAsync(input);
                process.StandardInput.Close();

                var output = await process.StandardOutput.ReadToEndAsync();

                await process.StandardError.ReadToEndAsync();
                await process.WaitForExitAsync();

                if (process.ExitCode != 0 || string.IsNullOrWhiteSpace(output))
                {
                    return (CalculateRiskInCSharp(logs), "Reguli interne");
                }

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var results = JsonSerializer.Deserialize<List<UserRiskResult>>(output, options);

                return (results ?? new List<UserRiskResult>(), "Python AI");
            }
            catch
            {
                return (CalculateRiskInCSharp(logs), "Reguli interne");
            }
        }

        private List<UserRiskResult> CalculateRiskInCSharp(List<SecurityLog> logs)
        {
            var relevantEvents = new[]
            {
                "Login eșuat",
                "Login blocat",
                "Cont blocat automat",
                "Tentativă acces neautorizat",
                "Scenariu comportamental suspect",
                "Incident securitate simulat",
                "Activitate suspectă simulată"
            };

            var relevantLogs = logs
                .Where(log => relevantEvents.Contains(log.EventType))
                .ToList();

            return relevantLogs
                .GroupBy(log => log.Username)
                .Select(group =>
                {
                    var failedLogins = group.Count(log => log.EventType == "Login eșuat");
                    var highRiskEvents = group.Count(log => log.RiskLevel == "Ridicat");
                    var mediumRiskEvents = group.Count(log => log.RiskLevel == "Mediu");
                    var totalEvents = group.Count();

                    var score = failedLogins * 20 + highRiskEvents * 25 + mediumRiskEvents * 10;

                    if (totalEvents > 10)
                    {
                        score += 10;
                    }

                    if (score > 100)
                    {
                        score = 100;
                    }

                    var classification = score >= 70
                        ? "Suspect"
                        : score >= 35
                            ? "Risc mediu"
                            : "Normal";

                    return new UserRiskResult
                    {
                        Username = group.Key,
                        TotalEvents = totalEvents,
                        FailedLogins = failedLogins,
                        HighRiskEvents = highRiskEvents,
                        MediumRiskEvents = mediumRiskEvents,
                        RiskScore = score,
                        Classification = classification
                    };
                })
                .OrderByDescending(result => result.RiskScore)
                .ToList();
        }

        private string CleanCsvValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "";
            }

            return value
                .Replace(";", " ")
                .Replace("\r", " ")
                .Replace("\n", " ");
        }

        private async Task LoadClientsList()
        {
            var clients = await context.Clients
                .OrderBy(client => client.Name)
                .ToListAsync();

            ViewBag.Clients = new SelectList(clients, "Id", "Name");
        }

        private async Task AddSecurityLog(string username, string eventType, string description, string riskLevel)
        {
            var currentUsername = User.Identity?.IsAuthenticated == true
                ? User.Identity.Name ?? username
                : username;

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "local";

            if (ipAddress == "::1" || ipAddress == "127.0.0.1")
            {
                ipAddress = "Localhost";
            }

            var log = new SecurityLog
            {
                Username = currentUsername,
                EventType = eventType,
                Description = description,
                IpAddress = ipAddress,
                RiskLevel = riskLevel,
                CreatedAt = DateTime.Now
            };

            context.SecurityLogs.Add(log);
            await context.SaveChangesAsync();
        }

        private async Task AddSecurityLogForSpecificUser(string username, string eventType, string description, string riskLevel)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "local";

            if (ipAddress == "::1" || ipAddress == "127.0.0.1")
            {
                ipAddress = "Localhost";
            }

            var log = new SecurityLog
            {
                Username = username,
                EventType = eventType,
                Description = description,
                IpAddress = ipAddress,
                RiskLevel = riskLevel,
                CreatedAt = DateTime.Now
            };

            context.SecurityLogs.Add(log);
            await context.SaveChangesAsync();
        }
    }
}