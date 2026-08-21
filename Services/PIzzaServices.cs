using pizza_store.Models;
using pizza_store.Data;
using Microsoft.EntityFrameworkCore;
using pizza_store.DTO;

namespace pizza_store.Services;


public class PizzaStoreService(AppDbContext _db)
{
    public record PizzaResult(bool Success, string? Error, Pizzas? Pizza);


    public IEnumerable<Pizzas> GetAllPizza() => _db.Pizzas.ToList();

    public Pizzas? GetPizzaById(int _id) => _db.Pizzas.Find(_id);

    public PizzaResult CreatePizza(Pizzas pizzas)
    {

        var existing = _db.Pizzas.Any(item => item.name == pizzas.name);
        if (existing)
        {
            return new PizzaResult(false, "Pizza already exist", null);
        }

        var toppingsExist = _db.Pizzas.Any(item => item.toppings_id == pizzas.toppings_id);
        if (toppingsExist)
        {
            return new PizzaResult(false, "Toppings already exist", null);
        }

        var toppingsNotExist = _db.Toppings.Any(item => item.id == pizzas.toppings_id);
        if (!toppingsNotExist)
        {
            return new PizzaResult(false, "Toppings not found", null);
        }

        if (pizzas.price <= 0)
        {
            return new PizzaResult(false, "Price must be greater than zero", null);
        }


        _db.Pizzas.Add(pizzas);
        _db.SaveChanges();
        return new PizzaResult(true, null, pizzas);
    }

    public PizzaResult UpdatePizza(int _id, Pizzas pizzas)
    {
        var existing = _db.Pizzas.FirstOrDefault(item => item.id == _id);
        if (existing == null)
        {
            return new PizzaResult(false, "Pizza not found", null);
        }

        var pizzaDuplicate = _db.Pizzas.Any(item => item.name == pizzas.name && item.id != _id);
        if (pizzaDuplicate)
        {
            return new PizzaResult(false, "Pizza already exist", null);
        }

        if (pizzas.toppings_id != 0)
        {
            var toppingExist = _db.Toppings.FirstOrDefault(item => item.id == pizzas.toppings_id);
            if (toppingExist == null)
            {
                return new PizzaResult(false, "Topping not found", null);
            }
        }

        if (pizzas.price <= 0)
        {
            return new PizzaResult(false, "Price must be greater than 0", null);
        }

        existing.name = pizzas.name;
        existing.toppings_id = pizzas.toppings_id;
        existing.price = pizzas.price;

        _db.SaveChanges();
        return new PizzaResult(true, null, existing);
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

        var toppingDuplicate = _db.Toppings.Any(item => item.name == toppings.name);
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
