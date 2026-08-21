using pizza_store.Models;
using Microsoft.EntityFrameworkCore;

namespace pizza_store.Data;

public class AppDbContext(DbContextOptions <AppDbContext> options) : DbContext(options) {
    public DbSet<Toppings> Toppings => Set<Toppings>();
    public DbSet<Pizzas> Pizzas => Set<Pizzas>();

}
