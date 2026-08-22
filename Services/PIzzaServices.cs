using pizza_store.Models;
using pizza_store.Data;
using Microsoft.EntityFrameworkCore;
using pizza_store.DTO;

namespace pizza_store.Services;


public class PizzaStoreService(AppDbContext _db)
{
    public record PizzaResult(bool Success, string? Error, Pizzas? Pizza);


    public IEnumerable<Pizzas> GetAllPizza() => _db.Pizzas.Include(pt => pt.PizzaToppings).ThenInclude(pt => pt.Topping).ToList();

    public Pizzas? GetPizzaById(int _id)
    {
        return _db.Pizzas.Include(pt => pt.PizzaToppings).ThenInclude(pt => pt.Topping).FirstOrDefault(p => p.id == _id);
    }

    public PizzaResult CreatePizza(Pizzas pizzas, List<int> toppings_id)
    {

        if (_db.Pizzas.Any(item => item.name == pizzas.name))
        {
            return new PizzaResult(false, "Pizza already exist", null);
        }

        foreach (var tids in toppings_id)
        {

            if (tids == 0) continue;

            var topping = _db.Toppings.Find(tids);
            if (topping == null)
            {
                return new PizzaResult(false, "Topping not found", null);
            }

            pizzas.PizzaToppings.Add(new PizzaTopping { Pizza = pizzas, Topping = topping });
        }

        if (pizzas.price <= 0)
        {
            return new PizzaResult(false, "Price must be greater than zero", null);
        }

        pizzas.createdAt = DateTime.UtcNow;
        pizzas.updatedAt = DateTime.UtcNow;

        _db.Pizzas.Add(pizzas);
        _db.SaveChanges();

        var savedPizza = _db.Pizzas
                .Include(p => p.PizzaToppings)
                .ThenInclude(pt => pt.Topping)
                .First(p => p.id == pizzas.id);

        return new PizzaResult(true, null, savedPizza);
    }

    public PizzaResult UpdatePizza(int id, Pizzas updatedPizza, List<int> toppingIds)
    {
        var existing = _db.Pizzas
            .Include(p => p.PizzaToppings) // ✅ load join rows
            .FirstOrDefault(p => p.id == id);

        if (existing == null)
            return new PizzaResult(false, "Pizza not found", null);

        var duplicate = _db.Pizzas.Any(p => p.name == updatedPizza.name && p.id != id);
        if (duplicate)
            return new PizzaResult(false, "Pizza already exists", null);

        if (updatedPizza.price <= 0)
            return new PizzaResult(false, "Price must be greater than 0", null);

        // ✅ update fields
        existing.name = updatedPizza.name;
        existing.price = updatedPizza.price;
        existing.updatedAt = DateTime.UtcNow;

        // ✅ clear old toppings
        existing.PizzaToppings.Clear();

        // ✅ add new toppings
        foreach (var tid in toppingIds)
        {
            if (tid == 0) continue;

            var topping = _db.Toppings.Find(tid);
            if (topping == null)
                return new PizzaResult(false, $"Topping with id {tid} not found", null);

            existing.PizzaToppings.Add(new PizzaTopping
            {
                PizzaId = existing.id,
                ToppingId = tid,
                Topping = topping
            });
        }

        _db.SaveChanges();

        // ✅ reload with toppings included
        var savedPizza = _db.Pizzas
            .Include(p => p.PizzaToppings)
            .ThenInclude(pt => pt.Topping)
            .First(p => p.id == existing.id);

        return new PizzaResult(true, null, savedPizza);
    }


    public PizzaResult DeletePizza(int _id)
    {
        var pizza = _db.Pizzas.Find(_id);
        if (pizza == null)
        {
            return new PizzaResult(false, "Pizza not found", null);
        }

        _db.Pizzas.Remove(pizza);
        _db.SaveChanges();
        return new PizzaResult(true, null, pizza);
    }


}

public class ToppingsService(AppDbContext _db)
{
    public record ToppingsResult(bool Success, string? Error, Toppings? Toppings);


    public IEnumerable<Toppings> GetAllToppings() => _db.Toppings.ToList();

    public Toppings? GetToppingsById(int _id) => _db.Toppings.Find(_id);

    public ToppingsResult CreateToppings(Toppings toppings)
    {

        var existing = _db.Toppings.Any(item => item.name == toppings.name);
        if (existing)
        {
            return new ToppingsResult(false, "Topping already exist", null);
        }


        _db.Toppings.Add(toppings);
        _db.SaveChanges();
        return new ToppingsResult(true, null, toppings);
    }

    public ToppingsResult UpdateToppings(int _id, Toppings toppings)
    {
        var existing = _db.Toppings.FirstOrDefault(item => item.id == _id);
        if (existing == null)
        {
            return new ToppingsResult(false, "Topping not found", null);
        }

        var toppingDuplicate = _db.Toppings.Any(item => item.name == toppings.name && item.id != _id);
        if (toppingDuplicate)
        {
            return new ToppingsResult(false, "Topping already exist", null);
        }


        existing.name = toppings.name;
        _db.SaveChanges();
        return new ToppingsResult(true, null, toppings);
    }

    public bool DeleteToppings(int _id)
    {
        var topping = _db.Toppings.Find(_id);
        if (topping == null) return false;

        _db.Toppings.Remove(topping);
        _db.SaveChanges();
        return true;
    }

}
