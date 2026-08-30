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
        public required Customer Customer { get; set; }
        public required Account Account { get; set; }
        public DateTime OwnershipStartDate { get; set; }
        public OwnershipType? OwnershipType { get; set; }
        public AccountStatus AccountStatus { get; set; }

    }
}
