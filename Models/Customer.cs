using System;
using System.Collections.Generic;
using System.Text;

namespace BankManagementSystem.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public long NationalId { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string? CustomerType { get; set; }
        public ICollection<Account> Accounts { get; set; } = new List<Account>();

    }
}
