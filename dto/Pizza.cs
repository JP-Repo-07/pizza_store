using pizza_store.Services;
using pizza_store.Data;
using pizza_store.Models;

namespace pizza_store.DTO;

public class PizzaDTO
{
    public string name { set; get; } = string.Empty;
    public string toppings_name { get; set; } = string.Empty;
    public int price { set; get; }
    public DateTime createAt { get; set; }
    public DateTime updateAt { get; set; }

    // Constructor that accepts PizzaResult
    public PizzaDTO(PizzaStoreService.PizzaResult result, AppDbContext db)
    {
        if (!result.Success || result.Pizza == null)
        {
            throw new ArgumentException(result.Error ?? "Invalid pizza result");
        }

        name = result.Pizza.name;
        price = result.Pizza.price;
        createAt = result.Pizza.createAt;
        updateAt = result.Pizza.updateAt;
        toppings_name = db.Toppings
                        .FirstOrDefault(t => t.id == result.Pizza.toppings_id)?.name
                        ?? "No Topping";
    }

    public PizzaDTO(Pizzas pizza, AppDbContext db)
    {
        name = pizza.name;
        price = pizza.price;
        createAt = pizza.createAt;
        updateAt = pizza.updateAt;
        toppings_name = db.Toppings
                          .FirstOrDefault(t => t.id == pizza.toppings_id)?.name
                          ?? "No Topping";
    }
}

public class ToppingsDTO
{
    public string name { set; get; } = string.Empty;
    public DateTime createAt { get; set; }
    public DateTime updateAt { get; set; }

    public ToppingsDTO(ToppingsService.ToppingsResult result, AppDbContext _db)
    {
        if (!result.Success || result.Toppings == null)
        {
            throw new ArgumentException(result.Error ?? "Invalid topping result");
        }

        name = result.Toppings.name;
        createAt = result.Toppings.createAt;
        updateAt = result.Toppings.updateAt;
    }

    public ToppingsDTO(Toppings toppings, AppDbContext _db)
    {
        name = toppings.name;
    }
}