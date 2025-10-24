using ILogger_DbContext_WebAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ILogger_DbContext_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ProductController> _logger;

        public ProductController(AppDbContext context, ILogger<ProductController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ✅ Only GET (Read) method for now
        [HttpGet(Name = "GetAllProducts")]
        public IActionResult GetAll()
        {
            try
            {
                _logger.LogInformation("Fetching all products from the database at {Time}", DateTime.UtcNow);

                var products = _context.Products.ToList();

                _logger.LogInformation("Successfully retrieved {Count} products", products.Count);
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving products at {Time}", DateTime.UtcNow);
                return StatusCode(500, "An error occurred while retrieving data.");
            }
        }
    }
}
