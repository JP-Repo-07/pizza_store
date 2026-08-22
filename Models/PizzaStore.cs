namespace pizza_store.Models;

public class Toppings
{
    public int id { set; get; }
    public string name { set; get; } = string.Empty;

    public DateTime createAt { set; get; }

    public DateTime updateAt { set; get; }

    public ICollection<PizzaTopping> PizzaToppings { get; set; } = new List<PizzaTopping>();
}

public class Pizzas
{
    public int id { set; get; }

    public int toppings_id { set; get; }

    public string name { set; get; } = string.Empty;

    public int price { set; get; }

    public DateTime createdAt { set; get; }

    public DateTime updatedAt { set; get; }

    public ICollection<PizzaTopping> PizzaToppings { get; set; } = new List<PizzaTopping>();
}

public class PizzaTopping
{
    public int PizzaId { get; set; }
    public Pizzas Pizza { get; set; } = null!;
    public int ToppingId { get; set; }
    public Toppings Topping { get; set; } = null!;
}