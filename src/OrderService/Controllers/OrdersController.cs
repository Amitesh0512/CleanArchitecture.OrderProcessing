using Microsoft.AspNetCore.Mvc;

namespace OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { message = "OrderService", endpoint = "GET /api/orders" });

    [HttpGet("{id}")]
    public IActionResult GetById(string id) => Ok(new { orderId = id, status = "Pending" });

    [HttpPost]
    public IActionResult Create([FromBody] object body) => Ok(new { orderId = Guid.NewGuid(), status = "Created" });
}
