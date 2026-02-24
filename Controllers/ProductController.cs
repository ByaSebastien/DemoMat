using DemoMat.Datas.Contexts;
using DemoMat.Models.Dtos;
using DemoMat.Models.Forms;
using DemoMat.Models.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DemoMat.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly DemoMatContext _context;

        public ProductController(DemoMatContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<List<ProductShortDto>> GetAll()
        {
            // Pagination et filtre c'est mieux
            var products = _context.Products
                .Select(p => p.ToShortDto())
                .ToList();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public ActionResult<ProductDto> GetById([FromRoute] int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            return Ok(product.ToDto());
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([FromBody] ProductForm form)
        {
            var product = form.ToEntity();

            _context.Products.Add(product);
            _context.SaveChanges();

            return NoContent();
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update([FromRoute] int id, [FromBody] ProductForm form)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            product.Name = form.Name;
            product.Description = form.Description;
            product.Price = form.Price;

            _context.SaveChanges();

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete([FromRoute] int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();
            _context.Products.Remove(product);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
