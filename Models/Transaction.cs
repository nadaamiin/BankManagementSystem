using System;
using System.Collections.Generic;
using System.Text;

namespace BankManagementSystem.Models
{
    public class Transaction
    {
        public int TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public string? Note { get; set; }
        public int AccountId { get; set; }
        public Account Account { get; set; } = null!;
    }
}
