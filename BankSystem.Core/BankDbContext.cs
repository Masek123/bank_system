using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Core.Data
{
    public class BankDbContext : DbContext
    {
        public DbSet<Person> Persons => Set<Person>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<CheckingAccount> CheckingAccounts => Set<CheckingAccount>();
        public DbSet<SavingsAccount> SavingsAccounts => Set<SavingsAccount>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbPath = Path.Combine(AppContext.BaseDirectory, "bank.db");
            optionsBuilder.UseSqlite($"Data source={dbPath}");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Person>().HasIndex(p => p.Pesel).IsUnique();
            modelBuilder.Entity<Account>().HasIndex(p => p.Iban).IsUnique();
            modelBuilder.Entity<Customer>().HasMany(c => c.Accounts).WithOne(a => a.Owner).HasForeignKey(a => a.OwnerId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
