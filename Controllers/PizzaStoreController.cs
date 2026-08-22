using Microsoft.AspNetCore.Mvc;
using pizza_store.Services;
using pizza_store.Models;
using pizza_store.DTO;
using pizza_store.Data;

namespace pizza_store.Controllers;

public class PizzaRequest
{
    public string Name { get; set; } = string.Empty;
    public int Price { get; set; }
    public List<int> ToppingIds { get; set; } = new();
}

public class ToppingRequest
{
    public string Name { get; set; } = string.Empty;
}

[ApiController]
[Route("api/[controller]")]
public class PizzaController(PizzaStoreService _service, AppDbContext _db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PizzaDTO>), 200)]
    public IActionResult GetAll()
    {
        var pizza = _service.GetAllPizza();
        var pizzaDto = pizza.Select(p => new PizzaDTO(p, _db)).ToList();
        return Ok(pizzaDto);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PizzaDTO), 200)]
    [ProducesResponseType(404)]
    public IActionResult GetById(int id)
    {
        var pizza = _service.GetPizzaById(id);
        return pizza is null ? NotFound() : Ok(new PizzaDTO(pizza, _db));
    }

    [HttpPost]
    [ProducesResponseType(typeof(PizzaDTO), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    public IActionResult Create(PizzaRequest req)
    {

        var data = new Pizzas
        {
            name = req.Name,
            price = req.Price,
            createdAt = DateTime.UtcNow,
            updatedAt = DateTime.UtcNow

        };

        var result = _service.CreatePizza(data, req.ToppingIds);

        if (!result.Success)
        {
            if (result.Error == "Pizza already exist")
                return Conflict(new { message = result.Error });

            if (result.Error == "Toppings not found")
                return Conflict(new { message = result.Error });

            if (result.Error == "Price must be greater than zero")
                return BadRequest(new { message = result.Error });
        }

        return Ok(new PizzaDTO(result, _db));
    }

    [HttpPatch("{id}")]
    [ProducesResponseType(typeof(PizzaDTO), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]

    public IActionResult Update(int id, PizzaRequest req)
    {

        var data = new Pizzas
        {
            name = req.Name,
            price = req.Price,
        };

        var result = _service.UpdatePizza(id, data, req.ToppingIds);

        if (!result.Success)
        {
            if (result.Error == "Pizza not found")
                return NotFound(new { message = result.Error });


            if (result.Error == "Pizza already exist")
                return Conflict(new { message = result.Error });

            if (result.Error == "Topping not found")
                return NotFound(new { message = result.Error });

            if (result.Error == "Price must be greater than 0")
                return BadRequest(new { message = result.Error });

        }

        return Ok(new PizzaDTO(result, _db));
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]

    public IActionResult Delete(int id)
    {
        var result = _service.DeletePizza(id);

        if (!result.Success)
        {
            if (result.Error == "Pizza not found")
                return NotFound(new { message = result.Error });
        }

        return NoContent();
    }

}

[ApiController]
[Route("api/[controller]")]
public class ToppingsController(ToppingsService _service, AppDbContext _db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ToppingsDTO>), 200)]
    public IActionResult GetAll() => Ok(_service.GetAllToppings());

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ToppingsDTO), 200)]
    [ProducesResponseType(404)]
    public IActionResult GetById(int id)
    {
        var topping = _service.GetToppingsById(id);
        return topping is null ? NotFound() : Ok(new ToppingsDTO(topping, _db));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ToppingsDTO), 201)]
    [ProducesResponseType(409)]
    public IActionResult Create(ToppingRequest req)
    {

        var data = new Toppings
        {
            name = req.Name,
            createAt = DateTime.UtcNow,
            updateAt = DateTime.UtcNow
        };

        var result = _service.CreateToppings(data);

        if (!result.Success)
        {
            if (result.Error == "Topping already exist")
                return Conflict(new { message = result.Error });
        }

        return Ok(new ToppingsDTO(result, _db));
    }

    [HttpPatch("{id}")]
    [ProducesResponseType(typeof(ToppingsDTO), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public IActionResult Update(int id, ToppingRequest req)
    {

        var data = new Toppings
        {
            name = req.Name
        };

        var result = _service.UpdateToppings(id, data);

        if (!result.Success)
        {
            if (result.Error == "Topping not found")
                return NotFound(new { message = result.Error });


            if (result.Error == "Topping already exist")
                return Conflict(new { message = result.Error });

        }

        return Ok(new ToppingsDTO(result, _db));
    }


    [HttpDelete("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public IActionResult Delete(int id)
    {
        var deleted = _service.DeleteToppings(id);
        return deleted ? NoContent() : NotFound();
    }
}