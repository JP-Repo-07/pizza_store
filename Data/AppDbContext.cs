using pizza_store.Models;
using Microsoft.EntityFrameworkCore;
using System.Formats.Tar;

namespace pizza_store.Data;

public class AppDbContext(DbContextOptions <AppDbContext> options) : DbContext(options) {
    public DbSet<Toppings> Toppings => Set<Toppings>();
    public DbSet<Pizzas> Pizzas => Set<Pizzas>();
    public DbSet<PizzaTopping> PizzaToppings => Set<PizzaTopping>();

    protected override void OnModelCreating(ModelBuilder _builder)
    {
        _builder.Entity<PizzaTopping>().HasKey(pt => new {pt.PizzaId, pt.ToppingId});
        _builder.Entity<PizzaTopping>().HasOne(pt => pt.Pizza).WithMany(pt => pt.PizzaToppings).HasForeignKey(pt => pt.PizzaId);
        _builder.Entity<PizzaTopping>().HasOne(pt => pt.Topping).WithMany(pt => pt.PizzaToppings).HasForeignKey(pt => pt.ToppingId);

    }
}
