using System;
using System.Collections.Generic;
using System.Text;

namespace BankManagementSystem.Models
{
    public enum OwnershipType
    {
        Primary,
        Co
    }
    public enum AccountStatus
    {
        Active,
        Closed
    }
    public class CustomerAccount
    {
        public int CustomerId { get; set; }
        public int AccountId { get; set; }
        public Customer Customer { get; set; }
        public Account Account { get; set; }
        public DateTime OwnershipStartDate { get; set; }
        public OwnershipType? OwnershipType { get; set; }
        public AccountStatus AccountStatus { get; set; }

    }
}
