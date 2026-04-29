using SimpleApi.Models;

namespace SimpleApi.Repositories;

public class InMemoryProductRepository : IProductRepository
{
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Laptop Pro",        Description = "High-performance laptop",     Price = 1299.99m, Stock = 10 },
        new Product { Id = 2, Name = "Wireless Mouse",    Description = "Ergonomic wireless mouse",    Price = 29.99m,   Stock = 150 },
        new Product { Id = 3, Name = "Mechanical Keyboard", Description = "RGB mechanical keyboard",  Price = 89.99m,   Stock = 75 },
    };

    private int _nextId = 4;

    public IEnumerable<Product> GetAll() => _products.AsReadOnly();

    public Product? GetById(int id) =>
        _products.FirstOrDefault(p => p.Id == id);

    public Product Create(CreateProductDto dto)
    {
        var product = new Product
        {
            Id          = _nextId++,
            Name        = dto.Name,
            Description = dto.Description,
            Price       = dto.Price,
            Stock       = dto.Stock,
            CreatedAt   = DateTime.UtcNow,
            UpdatedAt   = DateTime.UtcNow,
        };

        _products.Add(product);
        return product;
    }

    public Product? Update(int id, UpdateProductDto dto)
    {
        var product = GetById(id);
        if (product is null) return null;

        if (dto.Name        is not null) product.Name        = dto.Name;
        if (dto.Description is not null) product.Description = dto.Description;
        if (dto.Price       is not null) product.Price       = dto.Price.Value;
        if (dto.Stock       is not null) product.Stock       = dto.Stock.Value;

        product.UpdatedAt = DateTime.UtcNow;
        return product;
    }

    public bool Delete(int id)
    {
        var product = GetById(id);
        if (product is null) return false;

        _products.Remove(product);
        return true;
    }
}
