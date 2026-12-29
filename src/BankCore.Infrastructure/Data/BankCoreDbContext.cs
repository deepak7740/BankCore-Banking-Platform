
using BankCore.Domain.Entities;
using BankCore.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BankCore.Infrastructure.Data;

public class BankCoreDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public BankCoreDbContext(DbContextOptions<BankCoreDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<BankAccount> BankAccounts => Set<BankAccount>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Customer configuration
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.CustomerNumber)
                .IsRequired()
                .HasMaxLength(30);

            entity.HasIndex(x => x.CustomerNumber)
                .IsUnique();

            entity.Property(x => x.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(x => x.LastName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(200);
        });

        // Bank account configuration
        modelBuilder.Entity<BankAccount>(entity =>
        {
            entity.ToTable("BankAccounts");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.AccountNumber)
                .IsRequired()
                .HasMaxLength(30);

            entity.HasIndex(x => x.AccountNumber)
                .IsUnique();

            entity.Property(x => x.AccountType)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(x => x.Balance)
                .HasPrecision(19, 4);

            entity.Property(x => x.InitialBalance)
                .HasPrecision(19, 4);

            entity.HasIndex(x => x.CustomerId);
        });

        // Transaction configuration
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.ToTable("Transactions");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.TransactionReference)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(x => x.TransactionReference)
                .IsUnique();

            entity.Property(x => x.Amount)
                .HasPrecision(19, 4);

            entity.Property(x => x.TransactionType)
                .IsRequired()
                .HasMaxLength(30);

            entity.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(20);
        });

        // Ledger configuration
        modelBuilder.Entity<LedgerEntry>(entity =>
        {
            entity.ToTable("LedgerEntries");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.EntryType)
                .IsRequired()
                .HasMaxLength(10);

            entity.Property(x => x.Amount)
                .HasPrecision(19, 4);

            entity.HasIndex(x => x.TransactionId);
            entity.HasIndex(x => x.AccountId);
        });

        // Application User configuration
        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.HasOne<Customer>()
                .WithMany()
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(x => x.CustomerId)
                .IsUnique()
                .HasFilter("[CustomerId] IS NOT NULL");
        });
    }
}
