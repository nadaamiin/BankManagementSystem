using System;
using System.Collections.Generic;
using System.Text;

namespace BankManagementSystem.Models
{
    public class Branch
    {
        public int Code { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
    }
}
