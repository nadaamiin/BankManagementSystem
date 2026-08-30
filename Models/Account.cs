using System;
using System.Collections.Generic;
using System.Text;

namespace BankManagementSystem.Models
{
    public class Account
    {
        public int AccountNumber { get; set; }
        public decimal CurrentBalance { get; set; }
        public string AccountType { get; set; } = string.Empty;
        public DateTime OpeningDate { get; set; }
        public string BranchId { get; set; } = string.Empty;
        public Branch Branch { get; set; } = null!;
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    }
}
