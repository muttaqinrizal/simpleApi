using Microsoft.AspNetCore.Mvc;
using SimpleApi.Models;
using SimpleApi.Repositories;

namespace SimpleApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repo;

    public ProductsController(IProductRepository repo)
    {
        _repo = repo;
    }

    // GET api/products
    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll()
    {
        return Ok(_repo.GetAll());
    }

    // GET api/products/{id}
    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = _repo.GetById(id);
        return product is null ? NotFound(new { message = $"Product {id} not found." }) : Ok(product);
    }

    // POST api/products
    [HttpPost]
    public ActionResult<Product> Create([FromBody] CreateProductDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var created = _repo.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT api/products/{id}
    [HttpPut("{id:int}")]
    public ActionResult<Product> Update(int id, [FromBody] UpdateProductDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var updated = _repo.Update(id, dto);
        return updated is null ? NotFound(new { message = $"Product {id} not found." }) : Ok(updated);
    }

    // DELETE api/products/{id}
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _repo.Delete(id);
        return deleted ? NoContent() : NotFound(new { message = $"Product {id} not found." });
    }
}
