using AiPoweredBlog.UIWEB.Context;
using AiPoweredBlog.UIWEB.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AiPoweredBlog.UIWEB.Controllers
{
    [Route("Categories/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        // dependency injection of the BlogAiContext to interact with the database
        // if you use DI you have to report to program.cs 
        private readonly BlogAiContext _context;

        public CategoriesController(BlogAiContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetCategories()
        {
            var values = _context.Categories.ToList();
            return Ok(values);
        }

        [HttpGet("GetCategory")]
        public IActionResult GetCategory(int id)
        {
            var _value = _context.Categories.Find(id);
            return Ok(_value);
        }

        [HttpPost]
        public IActionResult CreateCategory(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
            return Ok("Kategori başarıyla oluşturuldu.");
        }

        [HttpDelete]
        public IActionResult DeleteCategory(int id)
        {
            var value = _context.Categories.Find(id);
            _context.Categories.Remove(value);
            _context.SaveChanges();
            return Ok("Silme işlemi başarılı.");
        }

        [HttpPut]
        public IActionResult UpdateCategory(Category category)
        {
            _context.Categories.Update(category);
            _context.SaveChanges();
            return Ok("Güncelleme işlemi başarılı.");
        }
    }
}
