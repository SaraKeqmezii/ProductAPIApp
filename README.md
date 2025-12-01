<!-- # Product API (Technical Assignment Submission)

A .NET 8 Web API implementing CRUD for Products with EF Core, JWT authentication, service layer, CQRS-style DTOs, and Swagger.

## Coverage
- .NET 8, ASP.NET Core Web API, EF Core 
- Entity: Product (Id, Name, Category, Price, StockQuantity, CreatedAt) 
- CRUD endpoints under `/api/products` 
- Filtering: `category`, `minPrice`, `maxPrice` 
- JWT-based auth with `/api/auth/register` and `/api/auth/login` 
- Service layer (no business logic in controllers) 
- DTOs for Create/Update/Read (CQRS) 
- EF Core InMemory by default; toggle SQL Server via `UseSqlServer` 
- Swagger with Bearer security UI 
- Optional extras: paging (`page`, `pageSize`), sorting (`sort`) 

## Run
```bash
dotnet restore
dotnet run --project ProductApiApp/ProductApiApp.csproj
```

Open Swagger UI:
- http://localhost:5123/swagger
- https://localhost:7123/swagger

## Endpoints
- `POST /api/auth/register` — returns `{ token }`
- `POST /api/auth/login` — returns `{ token }`
- `GET /api/products` — list (anonymous)
  - Query: `category`, `minPrice`, `maxPrice`, `page`, `pageSize`, `sort`
- `GET /api/products/{id}` — get by id (anonymous)
- `POST /api/products` — create (requires Bearer token)
- `PUT /api/products/{id}` — update (requires Bearer token)
- `DELETE /api/products/{id}` — delete (requires Bearer token)

## Notes
- `InStock` is computed in `ProductReadDto` as `StockQuantity > 0`.
- Seed data included for demo.
- To use SQL Server LocalDB instead of InMemory, set `"UseSqlServer": true` and update `ConnectionStrings`. -->


## How to run the project

1. Clone the repository:
2. Open the solution in Visual Studio or VS Code.
3. Build the project.
4. Run the project. It will start a local web server (e.g., https://localhost:7123).
5. Use Swagger or Postman to test the API endpoints.


## API Endpoints

### GET /api/products
- Returns a list of all products.
- Optional query params: category, minPrice, maxPrice.

### GET /api/products/{id}
- Returns a single product by id.

### POST /api/products
- Creates a new product.
- Required fields: Name, Category, Price.

### PUT /api/products/{id}
- Updates an existing product.

### DELETE /api/products/{id}
- Deletes a product by id.

