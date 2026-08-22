# Pizza Store API

A simple ASP.NET Core Web API project for managing pizzas and toppings.

---

## Tools Needed
Install the following before running the project:
- Visual Studio Code — IDE for coding  
- Git — version control  
- ASP.NET 8 Core SDK — to run Web API  
- Postman — for API testing  

---

## Download the Source Code
Open CMD and run:
```bash
git clone https://github.com/JP-Repo-07/pizza_store.git
```

## Dependencies
Since this project uses In‑Memory Database, install only:
```bash
dotnet add package Microsoft.EntityFrameworkCore.InMemory --version 8.*
```
```bash
dotnet restore
```

---

## Run the Program
```bash
dotnet run
```
You should see output like:

Building...
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5149
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development

Your API will be available at:
http://localhost:5149 (depends on what displays on your terminal)

---

## Testing API

### Using Postman
Get all pizzas → GET http://localhost:5149/api/pizza

Get pizza by ID → GET http://localhost:5149/api/pizza/{id}

Create pizza → POST http://localhost:5149/api/pizza

Body (JSON):
{
  "name": "Hawaiian",
  "price": 250,
  "toppings_id": 1
}

Update pizza → PATCH http://localhost:5149/api/pizza/{id}

Delete pizza → DELETE http://localhost:5149/api/pizza/{id}

* The same pattern applies to /api/toppings.
  
---

### Using Swagger UI
Run the app and open:
http://localhost:5149/swagger
