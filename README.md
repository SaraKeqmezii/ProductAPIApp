# ProductApiApp

Web API për menaxhimin e produkteve me ASP.NET Core.

## Teknologjitë

- ASP.NET Core (.NET 10)
- Entity Framework Core (In-Memory)
- AutoMapper
- Swagger

## API Endpoints

| Metoda | Endpoint             | Përshkrimi                  |
|--------|----------------------|-----------------------------|
| GET    | `/api/products`      | Merr të gjitha produktet    |
| GET    | `/api/products/{id}` | Merr një produkt sipas ID   |
| POST   | `/api/products`      | Krijon një produkt të ri    |
| PUT    | `/api/products/{id}` | Përditëson një produkt      |
| DELETE | `/api/products/{id}` | Fshin një produkt           |

## Si të Filloni

```bash
dotnet restore
dotnet run
```

Hapni Swagger: `https://localhost:<port>/swagger`
