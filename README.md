## How to run the project

1. Clone the repository:
2. Open the solution in Visual Studio or VS Code.
3. Build the project.
4. Run the project. It will start a local web server (e.g., https://localhost:7123/swagger).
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

