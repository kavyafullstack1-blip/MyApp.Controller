using Microsoft.AspNetCore.Mvc;

namespace MyApp.Controller.Controllers;


    [ApiController]
    [Route("api/[controller]")] // Maps to: /api/products
    public class ProductsController : ControllerBase
    {
        // GET: /api/products
        [HttpGet]
        public IActionResult GetAll()
        {
            var products = new[] { "Laptop", "Mouse", "Keyboard" };
            return Ok(products);
        }

        // GET: /api/products/5
        [HttpGet("{id:int}")] // ':int' enforces that id must be an integer
        public IActionResult GetById(int id)
        {
            return Ok(new { Id = id, Name = $"Product {id}" });
        }

        // POST: /api/products
        [HttpPost]
        public IActionResult Create([FromBody] string productName)
        {
            return Created("", new { Name = productName });
        }
    }

