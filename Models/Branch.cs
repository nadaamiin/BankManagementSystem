using System;
using System.Collections.Generic;
using System.Text;

namespace BankManagementSystem.Models
{
    public class Branch
    {
        public string Code { get; set; } = string.Empty;
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public int ManagerId { get; set; }
        public Manager BranchManager { get; set; } = null!;

        public ICollection<Account> Accounts { get; set; } = new List<Account>();
    }
}
