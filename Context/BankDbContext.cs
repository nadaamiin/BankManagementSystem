using BankManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankManagementSystem.Context
{
    public class BankDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.; Database=NationalBankDb; Trusted_Connection=true; TrustServerCertificate=true;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Branch>()
                .HasKey(key => key.Code);

            modelBuilder.Entity<Branch>()
                .HasOne(b => b.BranchManager)
                .WithOne(m => m.Branch)
                .HasForeignKey<Branch>(f => f.ManagerId)
                .IsRequired();

            modelBuilder.Entity<Account>()
                .HasKey(key => key.AccountNumber);

            modelBuilder.Entity<Account>()
                .Property(a => a.AccountNumber)
                .ValueGeneratedNever();

            modelBuilder.Entity<Branch>()
                .Property(b => b.Code)
                .ValueGeneratedNever();

            modelBuilder.Entity<Transaction>()
                .HasKey(key => key.TransactionNumber);

            modelBuilder.Entity<Account>()
                .HasOne(b => b.Branch)
                .WithMany(a => a.Accounts)
                .HasForeignKey(fk => fk.BranchId)
                .IsRequired();

            modelBuilder.Entity<Transaction>()
                .HasOne(a => a.Account)
                .WithMany(t => t.Transactions)
                .HasForeignKey(fk => fk.AccountId)
                .IsRequired();

            modelBuilder.Entity<CustomerAccount>()
                .HasKey(e => new
                {
                    e.AccountId,
                    e.CustomerId
                });
        }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }
    }
}
