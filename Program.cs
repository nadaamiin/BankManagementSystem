using BankManagementSystem.Context;
using BankManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BankManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new BankDbContext();
            context.Database.EnsureCreated();
            SeedIfEmpty(context);

            bool running = true;
            while (running)
            {
                ShowMenu();
                int choice = ReadInt("Enter choice: ");
                Console.WriteLine();

                switch (choice)
                {
                    case 1: AddCustomer(context); break;
                    case 2: OpenAccount(context); break;
                    case 3: UpdateAccountStatus(context); break;
                    case 4: RemoveAccount(context); break;
                    case 5: ListCustomers(context); break;
                    case 0: running = false; break;
                    default: Console.WriteLine("Invalid choice. Please select 0-5."); break;
                }

                if (running)
                {
                    Pause();
                }
            }

            Console.WriteLine("Goodbye.");
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to return to the menu ...");
            try
            {
                Console.ReadKey(true);
            }
            catch (InvalidOperationException)
            {
                Console.ReadLine();
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("National Bank - Management");
            Console.WriteLine();
            Console.WriteLine("1) Add a new Customer");
            Console.WriteLine("2) Open a new Account for a Customer");
            Console.WriteLine("3) Update Account Status (Active / Closed)");
            Console.WriteLine("4) Remove an Account from a Customer");
            Console.WriteLine("5) List all Customers (with accounts)");
            Console.WriteLine("0) Exit");
            Console.WriteLine();
        }

        static void AddCustomer(BankDbContext ctx)
        {
            Console.WriteLine("Add New Customer");

            string name = ReadNonEmpty("Full Name : ", "Full name");
            long nationalId = ReadLong("National ID : ");
            DateOnly dob = ReadDate("Date of Birth (yyyy-MM-dd) : ");
            string email = ReadEmail("Email : ");
            string phone = ReadNonEmpty("Phone : ", "Phone");
            string address = ReadNonEmpty("Address : ", "Address");

            Console.WriteLine("Customer Type:");
            Console.WriteLine("  1) Individual");
            Console.WriteLine("  2) Business");
            int t = ReadIntInRange("  Choice: ", 1, 2);
            string customerType = t == 1 ? "Individual" : "Business";

            var customer = new Customer
            {
                FullName = name,
                NationalId = nationalId,
                DateOfBirth = dob,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = customerType
            };

            ctx.Customers.Add(customer);
            ctx.SaveChanges();

            Console.WriteLine($"\nCustomer created successfully. CustomerId = {customer.Id}");
        }

        static void OpenAccount(BankDbContext ctx)
        {
            Console.WriteLine("Open New Account");

            int accNum = ReadInt("Account Number : ");

            Console.WriteLine("Account Type:");
            Console.WriteLine("  1) Savings");
            Console.WriteLine("  2) Current");
            Console.WriteLine("  3) Business");
            int t = ReadIntInRange("  Choice: ", 1, 3);
            string accType = t switch { 1 => "Savings", 2 => "Current", _ => "Business" };

            string branchCode = ReadNonEmpty("Branch Code : ", "Branch code");
            int custId = ReadInt("Customer Id : ");

            Console.WriteLine("Ownership Role:");
            Console.WriteLine("  1) Primary");
            Console.WriteLine("  2) CoHolder");
            int r = ReadIntInRange("  Choice: ", 1, 2);
            OwnershipType ownership = r == 1 ? OwnershipType.Primary : OwnershipType.Co;

            Console.WriteLine($"Validating branch '{branchCode}' and customer #{custId} ...");

            var branch = ctx.Branches.FirstOrDefault(b => b.Code == branchCode);
            if (branch == null)
            {
                Console.WriteLine($"Error: Branch '{branchCode}' does not exist.");
                return;
            }

            var customer = ctx.Customers.FirstOrDefault(c => c.Id == custId);
            if (customer == null)
            {
                Console.WriteLine($"Error: Customer #{custId} does not exist.");
                return;
            }

            if (ctx.Accounts.Any(a => a.AccountNumber == accNum))
            {
                Console.WriteLine($"Error: Account '{accNum}' already exists.");
                return;
            }

            if (ctx.CustomerAccounts.Any(ca => ca.AccountId == accNum && ca.CustomerId == custId))
            {
                Console.WriteLine("Error: This customer already owns that account.");
                return;
            }

            var account = new Account
            {
                AccountNumber = accNum,
                AccountType = accType,
                BranchId = branchCode,
                CurrentBalance = 0,
                OpeningDate = DateTime.Now
            };

            ctx.Accounts.Add(account);
            ctx.CustomerAccounts.Add(new CustomerAccount
            {
                AccountId = accNum,
                CustomerId = custId,
                Customer = customer,
                Account = account,
                OwnershipType = ownership,
                AccountStatus = AccountStatus.Active,
                OwnershipStartDate = DateTime.Now
            });

            ctx.SaveChanges();

            Console.WriteLine($"Account '{accNum}' created and linked to customer {custId} as {ownership} owner.");
        }

        static void UpdateAccountStatus(BankDbContext ctx)
        {
            Console.WriteLine("Update Account Status");

            int accNum = ReadInt("Account Number : ");
            int custId = ReadInt("Customer Id : ");

            var link = ctx.CustomerAccounts
                .FirstOrDefault(ca => ca.AccountId == accNum && ca.CustomerId == custId);

            if (link == null)
            {
                Console.WriteLine("Error: No ownership link found for that account/customer.");
                return;
            }

            Console.WriteLine("New Status:");
            Console.WriteLine("  1) Active");
            Console.WriteLine("  2) Closed");
            int s = ReadIntInRange("  Choice: ", 1, 2);
            link.AccountStatus = s == 1 ? AccountStatus.Active : AccountStatus.Closed;

            ctx.SaveChanges();

            Console.WriteLine($"Status updated to {link.AccountStatus}.");
        }

        static void RemoveAccount(BankDbContext ctx)
        {
            Console.WriteLine("Remove Account From Customer");

            int accNum = ReadInt("Account Number : ");
            int custId = ReadInt("Customer Id : ");

            var link = ctx.CustomerAccounts
                .FirstOrDefault(ca => ca.AccountId == accNum && ca.CustomerId == custId);

            if (link == null)
            {
                Console.WriteLine("Error: No ownership link found for that account/customer.");
                return;
            }

            ctx.CustomerAccounts.Remove(link);

            int remaining = ctx.CustomerAccounts.Count(ca => ca.AccountId == accNum);

            if (remaining == 0)
            {
                var account = ctx.Accounts.FirstOrDefault(a => a.AccountNumber == accNum);
                if (account != null)
                    ctx.Accounts.Remove(account);

                ctx.SaveChanges();
                Console.WriteLine("Ownership link deleted.");
                Console.WriteLine($"That was the last owner - account '{accNum}' was also removed.");
            }
            else
            {
                ctx.SaveChanges();
                Console.WriteLine("Ownership link deleted.");
            }
        }

        static void ListCustomers(BankDbContext ctx)
        {
            Console.WriteLine("--- All Customers");

            var customers = ctx.Customers.OrderBy(c => c.Id).AsNoTracking().ToList();

            foreach (var c in customers)
            {
                Console.WriteLine($"\n#{c.Id} {c.FullName} ({c.CustomerType})");

                var links = ctx.CustomerAccounts.AsNoTracking()
                    .Include(ca => ca.Account)
                        .ThenInclude(a => a.Branch)
                    .Where(ca => ca.CustomerId == c.Id)
                    .ToList();

                if (links.Count == 0)
                {
                    Console.WriteLine("  (no accounts)");
                    continue;
                }

                foreach (var l in links)
                {
                    var acc = l.Account;
                    Console.WriteLine($"  {acc.AccountNumber}-{Abbreviate(acc.AccountType)}");
                    Console.WriteLine($"    Balance: {acc.CurrentBalance:N2}");
                    Console.WriteLine($"    {l.OwnershipType}  {l.AccountStatus}  @ {acc.Branch?.Name ?? acc.BranchId}");
                }
            }
        }

        static void SeedIfEmpty(BankDbContext ctx)
        {
            if (ctx.Customers.Any())
                return;

            var m1 = new Manager
            {
                FullName = "Cairo Branch Manager",
                Email = "cairo@bank.com",
                HireDate = new DateOnly(2015, 1, 1),
                PhoneNumber = "01000000001"
            };
            var m2 = new Manager
            {
                FullName = "Alexandria Branch Manager",
                Email = "alex@bank.com",
                HireDate = new DateOnly(2016, 1, 1),
                PhoneNumber = "01000000002"
            };
            ctx.Managers.AddRange(m1, m2);
            ctx.SaveChanges();

            var b1 = new Branch
            {
                Code = "CAI-01",
                Name = "Cairo Main Branch",
                Address = "Cairo",
                PhoneNumber = "01000000001",
                BranchManager = m1
            };
            var b2 = new Branch
            {
                Code = "ALX-01",
                Name = "Alexandria Branch",
                Address = "Alexandria",
                PhoneNumber = "01000000002",
                BranchManager = m2
            };
            ctx.Branches.AddRange(b1, b2);
            ctx.SaveChanges();

            var c1 = new Customer
            {
                FullName = "Ahmed Ali",
                NationalId = 12345678901,
                DateOfBirth = new DateOnly(1990, 5, 10),
                Email = "ahmed@mail.com",
                PhoneNumber = "01111111111",
                Address = "Cairo",
                CustomerType = "Individual"
            };
            var c2 = new Customer
            {
                FullName = "Nile Trading LLC",
                NationalId = 12345678902,
                DateOfBirth = new DateOnly(2005, 1, 1),
                Email = "nile@biz.com",
                PhoneNumber = "01222222222",
                Address = "Cairo",
                CustomerType = "Business"
            };
            ctx.Customers.AddRange(c1, c2);
            ctx.SaveChanges();

            var a1 = new Account
            {
                AccountNumber = 2001,
                AccountType = "Current",
                BranchId = "CAI-01",
                CurrentBalance = 15400,
                OpeningDate = DateTime.Now
            };
            var a2 = new Account
            {
                AccountNumber = 3000,
                AccountType = "Business",
                BranchId = "ALX-01",
                CurrentBalance = 120000,
                OpeningDate = DateTime.Now
            };
            ctx.Accounts.AddRange(a1, a2);
            ctx.SaveChanges();

            ctx.CustomerAccounts.AddRange(
                new CustomerAccount
                {
                    AccountId = 2001,
                    CustomerId = c1.Id,
                    Customer = c1,
                    Account = a1,
                    OwnershipType = OwnershipType.Primary,
                    AccountStatus = AccountStatus.Active,
                    OwnershipStartDate = DateTime.Now
                },
                new CustomerAccount
                {
                    AccountId = 3000,
                    CustomerId = c2.Id,
                    Customer = c2,
                    Account = a2,
                    OwnershipType = OwnershipType.Primary,
                    AccountStatus = AccountStatus.Active,
                    OwnershipStartDate = DateTime.Now
                });
            ctx.SaveChanges();
        }

        static string Abbreviate(string type) => type switch
        {
            "Savings" => "SAV",
            "Current" => "CUR",
            "Business" => "BUS",
            _ => type.ToUpper()
        };

        static string ReadNonEmpty(string prompt, string field)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = (Console.ReadLine() ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(input))
                    return input;
                Console.WriteLine($"  -> {field} cannot be empty.");
            }
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();
                if (int.TryParse(input, out int value))
                    return value;
                Console.WriteLine("  -> Invalid number. Please enter a valid integer.");
            }
        }

        static long ReadLong(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();
                if (long.TryParse(input, out long value))
                    return value;
                Console.WriteLine("  -> Invalid number. Please enter a valid integer.");
            }
        }

        static int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                int value = ReadInt(prompt);
                if (value >= min && value <= max)
                    return value;
                Console.WriteLine($"  -> Please enter a number between {min} and {max}.");
            }
        }

        static DateOnly ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();
                if (DateOnly.TryParseExact(input, "yyyy-MM-dd", out var date))
                {
                    if (date > DateOnly.FromDateTime(DateTime.Today))
                    {
                        Console.WriteLine("  -> Date of birth cannot be in the future.");
                        continue;
                    }
                    return date;
                }
                Console.WriteLine("  -> Invalid date. Use format yyyy-MM-dd.");
            }
        }

        static string ReadEmail(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = (Console.ReadLine() ?? string.Empty).Trim();
                if (input.Contains('@') && input.Contains('.') && !input.Contains(' '))
                    return input;
                Console.WriteLine("  -> Invalid email address.");
            }
        }
    }
}
