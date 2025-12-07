using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindWebApi.Data;
using NorthwindWebApi.Models;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace NorthwindWebApi.Controllers
{
    /// <summary>
    /// контроллер CRUD операций для товаров
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly NorthwindDbContext _context;

        /// <summary>
        /// создаёт экземпляр контроллера
        /// </summary>
        /// <param name="context">контекст базы данных</param>
        public ProductsController(NorthwindDbContext context) =>
            _context = context;

        /// <summary>
        /// возвращает список товаров
        /// </summary>
        /// <returns>список продуктов</returns>
        [HttpGet]
        public async Task<IActionResult> Get() =>
            Ok(await _context.Products.ToListAsync());

        /// <summary>
        /// возвращает товар по ID
        /// </summary>
        /// <param name="id">идентификатор товара</param>
        /// <returns>товар или код 404</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var product = await _context.Products.FindAsync(id);
            return product is null ? NotFound() : Ok(product);
        }

        /// <summary>
        /// создаёт новый товар
        /// </summary>
        /// <param name="product">модель товара</param>
        /// <returns>созданный ресурс</returns>
        [HttpPost]
        public async Task<IActionResult> Post(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = product.ProductID }, product);
        }

        /// <summary>
        /// изменяет существующий товар
        /// </summary>
        /// <param name="id">id товара</param>
        /// <param name="product">модель товара</param>
        /// <returns>код результата</returns>
        /// <exception cref="ArgumentException">id не совпадает</exception>
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Product product)
        {
            if (id != product.ProductID)
                return BadRequest();

            _context.Entry(product).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// удаляет товар по ID
        /// </summary>
        /// <param name="id">идентификатор товара</param>
        /// <returns>код результата</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product is null)
                return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
