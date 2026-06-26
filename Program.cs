using Microsoft.EntityFrameworkCore;
using SecureBusinessManager.Data;
using SecureBusinessManager.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using SecureBusinessManager.Services;

namespace SecureBusinessManager
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            builder.Services.AddScoped<PasswordService>();

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Auth/Login";
                    options.LogoutPath = "/Auth/Logout";
                    options.AccessDeniedPath = "/Auth/AccessDenied";
                });

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            using (var scope = app.Services.CreateScope())
            {
                var database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                if (!database.Clients.Any())
                {
                    database.Clients.AddRange(
                        new Client
                        {
                            Name = "Atlas Consulting",
                            Email = "contact@atlas.ro",
                            Phone = "0742 110 320",
                            Status = "Activ",
                            ContractValue = 18500
                        },
                        new Client
                        {
                            Name = "Green Market SRL",
                            Email = "office@greenmarket.ro",
                            Phone = "0731 884 210",
                            Status = "Activ",
                            ContractValue = 9200
                        },
                        new Client
                        {
                            Name = "Nova Retail Group",
                            Email = "sales@novaretail.ro",
                            Phone = "0755 430 981",
                            Status = "Verificare",
                            ContractValue = 12750
                        }
                    );

                    database.SaveChanges();
                }

                if (!database.Invoices.Any())
                {
                    var clients = database.Clients.ToList();

                    if (clients.Any())
                    {
                        database.Invoices.AddRange(
                            new Invoice
                            {
                                InvoiceNumber = "INV-1042",
                                ClientId = clients[0].Id,
                                IssueDate = DateTime.Now.AddDays(-2),
                                DueDate = DateTime.Now.AddDays(28),
                                Amount = 4800,
                                Status = "Plătită",
                                Description = "Servicii consultanță business"
                            },
                            new Invoice
                            {
                                InvoiceNumber = "INV-1041",
                                ClientId = clients.Count > 1 ? clients[1].Id : clients[0].Id,
                                IssueDate = DateTime.Now.AddDays(-4),
                                DueDate = DateTime.Now.AddDays(26),
                                Amount = 2350,
                                Status = "În așteptare",
                                Description = "Abonament servicii digitale"
                            },
                            new Invoice
                            {
                                InvoiceNumber = "INV-1040",
                                ClientId = clients.Count > 2 ? clients[2].Id : clients[0].Id,
                                IssueDate = DateTime.Now.AddDays(-8),
                                DueDate = DateTime.Now.AddDays(-1),
                                Amount = 7100,
                                Status = "Restantă",
                                Description = "Implementare sistem intern"
                            }
                        );

                        database.SaveChanges();
                    }
                }

                if (!database.Transactions.Any())
                {
                    var clients = database.Clients.ToList();

                    if (clients.Any())
                    {
                        database.Transactions.AddRange(
                            new Transaction
                            {
                                ClientId = clients[0].Id,
                                Type = "Încasare",
                                Amount = 3400,
                                TransactionDate = DateTime.Now.AddDays(-1),
                                Status = "Confirmată",
                                Description = "Încasare parțială factură"
                            },
                            new Transaction
                            {
                                ClientId = clients.Count > 1 ? clients[1].Id : clients[0].Id,
                                Type = "Plată",
                                Amount = 1250,
                                TransactionDate = DateTime.Now.AddDays(-3),
                                Status = "Confirmată",
                                Description = "Plată servicii operaționale"
                            },
                            new Transaction
                            {
                                ClientId = clients.Count > 2 ? clients[2].Id : clients[0].Id,
                                Type = "Încasare",
                                Amount = 8900,
                                TransactionDate = DateTime.Now.AddDays(-5),
                                Status = "Verificare",
                                Description = "Tranzacție cu valoare ridicată"
                            }
                        );

                        database.SaveChanges();
                    }
                }

            }

            app.Run();
        }
    }
}