using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using McQueenMotors.Domain.Entities;
using McQueenMotors.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace McQueenMotors.Infrastructure.Data;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Car> Cars { get; set; }
    public DbSet<Expense> Expenses { get; set; }
    public DbSet<Sale> Sales { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Car>()
            .Property(car => car.PurchasePrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Car>()
            .Property(car => car.ListingPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Expense>()
            .Property(expense => expense.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Sale>()
            .Property(sale => sale.SalePrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Sale>()
            .Property(sale => sale.Profit)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Car>()
            .HasMany(car => car.Expenses)
            .WithOne(expense => expense.Car)
            .HasForeignKey(expense => expense.CarId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Car>()
            .HasOne(car => car.Sale)
            .WithOne(sale => sale.Car)
            .HasForeignKey<Sale>(sale => sale.CarId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}