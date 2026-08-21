# pizza_store
**Instructions on how to setups and run the code.**

**Install the tools needed:**
Visual Studio Code — IDE for coding
Git — version control
ASP.NET 8 Core SDK — to run Web API
Postman — for API testing
-----------------------------------------------------------------------------------
**Download the source code from Git:**
Open CMD and use "git clone https://github.com/JP-Repo-07/pizza_store.git" to properly download the source code.
Click the folder and click Open in Code
-----------------------------------------------------------------------------------
**Dependencies(s):**
Open Visual Studio Code then press Ctrl + J to open the terminal then put this.
  * dotnet add package Microsoft.EntityFrameworkCore.InMemory --version 8.* (specify the version for compatibility)
  * dotnet restore (to install dependencies)

To run the program:
  * dotnet run
-----------------------------------------------------------------------------------
**After running the program you will see something like this:**
Building...                      
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5149
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Development
info: Microsoft.Hosting.Lifetime[0]
-----------------------------------------------------------------------------------

The "http://localhost:5149" will be your link

-----------------------------------------------------------------------------------
**Testing the API**
Using Postman
Get all pizzas → GET https://localhost:5149/api/pizza

Get pizza by ID → GET https://localhost:5149/api/pizza/{id}

Create pizza → POST https://localhost:5149/api/pizza

Body (JSON):
{
  "name": "Hawaiian",
  "price": 250,
  "toppings_id": 1
}

Update pizza → PATCH https://localhost:5149/api/pizza/{id}

Delete pizza → DELETE https://localhost:5149/api/pizza/{id}
-----------------------------------------------------------------------------------

The pattern applies to /api/toppings

-----------------------------------------------------------------------------------

You can test direct in the browser using the Swagger UI
https://localhost:5149/swagger
