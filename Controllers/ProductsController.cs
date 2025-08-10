using InTechHubApiTask.Interfaces;
using InTechHubApiTask.Models;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repo;

    public ProductsController(IProductRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _repo.GetAll(); 
        return Ok(products);
    }


    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _repo.GetById(id);
        return product != null ? Ok(product) : NotFound();
    }

    [HttpPost]
    public IActionResult Create(ProductModel product)
    {
        _repo.Add(product);
        return Ok();
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, ProductModel product)
    {
        product.Id = id;
        _repo.Update(product);
        return Ok();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _repo.Delete(id);
        return Ok();
    }
}
