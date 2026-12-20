using Microsoft.AspNetCore.Mvc;
using ModelBindingPr.Models;
using ModelBindingPr.Services;

namespace ModelBindingPr.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController:ControllerBase
{
    private readonly ProductService _productService;
    public ProductsController(ProductService productService)
    {
        _productService = productService;
    }
    [HttpGet]
    public async Task<ActionResult> GetProducts()
    {
        var products = await _productService.GetProducts();
        return Ok(products);
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProduct(int id)
    {
        var product = await _productService.GetProduct(id);
        if (product == null)
        {
            return NotFound();
        }
        return Ok(product);
    }
    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct([FromBody]Product product)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest("Invalid data");
        }
        await _productService.CreateProduct(product);
        return Created($"/api/products/{product.Id}",product);
    }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product product)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest("Invalid data");
        }
        product.Id = id;
        var updatedProduct = await _productService.UpdateProduct(product);
        if(updatedProduct == null)
        {
            return NotFound();
        }
        return Ok(updatedProduct);
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var deleteProduct = await _productService.DeleteProduct(id);
        if (deleteProduct == null)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchProducts([FromQuery] string name)
    {
        var foundedProducts = await _productService.FindByName(name);
        return Ok(foundedProducts);
    }   
}