namespace pizza_store.Models;

public class Toppings
{
    public int id { set; get; }
    public string name { set; get; } = string.Empty;

    public DateTime createAt { set; get; }

    public DateTime updateAt { set; get; }
}

public class Pizzas
{
    public int id { set; get; }

    public int toppings_id { set; get; }

    public string name { set; get; } = string.Empty;

    public int price { set; get; }

    public DateTime createAt { set; get; }

    public DateTime updateAt { set; get; }
}