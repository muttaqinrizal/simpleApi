# SimpleApi

A simple **REST API** built with **ASP.NET Core (.NET 10)** demonstrating full CRUD operations on a `Products` resource using an in-memory store.

---

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download) or later
- `bash` (for the run script)
- `lsof` (optional — used by `run.sh` for port cleanup)

---

## Project Structure

```
SimpleApi/
├── Controllers/
│   └── ProductsController.cs     # CRUD endpoints
├── Models/
│   └── Product.cs                # Product model + DTOs
├── Repositories/
│   ├── IProductRepository.cs     # Repository interface
│   └── InMemoryProductRepository.cs  # In-memory data store (seed data included)
├── Properties/
│   └── launchSettings.json       # Port / environment settings
├── Program.cs                    # App entry point + DI wiring
├── SimpleApi.http                # Sample HTTP requests (VS Code REST Client)
├── run.sh                        # Convenience run script
└── appsettings.json
```

---

## Getting Started

### 1. Clone / open the project

```bash
cd /path/to/simpleApi
```

### 2. Run the API

```bash
./run.sh
```

The server starts at **`http://localhost:5047`**.

#### Script options

| Command | Description |
|---------|-------------|
| `./run.sh` | Build & run in **Development** mode |
| `./run.sh --prod` | Build & run in **Production** mode |
| `./run.sh --build` | Build only, do not start server |
| `./run.sh --help` | Show help |

> The script automatically kills any process already using the port before starting.

### 3. Manual run (without script)

```bash
dotnet run
```

---

## API Endpoints

Base URL: `http://localhost:5047`

### Health Check

```
GET /
```

**Response `200 OK`**
```json
{
  "status": "running",
  "version": "1.0.0",
  "docs": "Use /api/products to interact with the Products resource."
}
```

---

### Products

#### Get all products

```
GET /api/products
```

**Response `200 OK`**
```json
[
  {
    "id": 1,
    "name": "Laptop Pro",
    "description": "High-performance laptop",
    "price": 1299.99,
    "stock": 10,
    "createdAt": "2026-04-29T08:00:00Z",
    "updatedAt": "2026-04-29T08:00:00Z"
  }
]
```

---

#### Get product by ID

```
GET /api/products/{id}
```

| Status | Description |
|--------|-------------|
| `200 OK` | Product found |
| `404 Not Found` | Product does not exist |

---

#### Create a product

```
POST /api/products
Content-Type: application/json
```

**Request body**
```json
{
  "name": "USB-C Hub",
  "description": "7-in-1 USB-C hub",
  "price": 49.99,
  "stock": 200
}
```

**Response `201 Created`** — returns the created product with its assigned `id`.

---

#### Update a product

```
PUT /api/products/{id}
Content-Type: application/json
```

All fields are **optional** — only the fields you send will be updated.

```json
{
  "price": 1199.99,
  "stock": 8
}
```

| Status | Description |
|--------|-------------|
| `200 OK` | Product updated |
| `404 Not Found` | Product does not exist |

---

#### Delete a product

```
DELETE /api/products/{id}
```

| Status | Description |
|--------|-------------|
| `204 No Content` | Product deleted |
| `404 Not Found` | Product does not exist |

---

## Testing with VS Code REST Client

Install the [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) extension, then open `SimpleApi.http` and click **Send Request** above any request.

## Testing with curl

```bash
# Get all
curl http://localhost:5047/api/products

# Get one
curl http://localhost:5047/api/products/1

# Create
curl -X POST http://localhost:5047/api/products \
  -H "Content-Type: application/json" \
  -d '{"name":"Monitor","description":"4K display","price":399.99,"stock":30}'

# Update
curl -X PUT http://localhost:5047/api/products/1 \
  -H "Content-Type: application/json" \
  -d '{"price":1099.99}'

# Delete
curl -X DELETE http://localhost:5047/api/products/2
```

---

## Extending the API

The repository pattern makes it easy to swap the in-memory store for a real database:

1. Install EF Core: `dotnet add package Microsoft.EntityFrameworkCore.SqlServer` (or Postgres/SQLite)
2. Create a `DbContext` and an `EfProductRepository : IProductRepository`
3. Register it in `Program.cs` — no changes needed in the controller

---

## License

MIT
