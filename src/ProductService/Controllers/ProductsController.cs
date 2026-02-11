using Microsoft.AspNetCore.Mvc;

namespace ProductService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { message = "ProductService", endpoint = "GET /api/products" });

    [HttpGet("{id}")]
    public IActionResult GetById(string id) => Ok(new { productId = id, name = "Sample Product", price = 9.99m });
}
