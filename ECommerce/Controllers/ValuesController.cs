using Microsoft.AspNetCore.Mvc;
using ECommerce.Data;
using ECommerce.Model;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;

namespace ECommerce.Controllers
{
    //[Route("api/[controller]")]
    //public class ValuesController : ControllerBase
    //{
    //    private readonly ECommerceContext _context;

    //    public ValuesController(ECommerceContext context)
    //    {
    //        _context = context;
    //    }

    //    // POST: api/products
    //    [HttpPost]
    //    public IActionResult Create([FromBody] Product product) 
    //    {
    //        if (!ModelState.IsValid)   
    //            return BadRequest(ModelState);

    //        _context.Products.Add(product);
    //        _context.SaveChanges();
    //        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    //    }

    //    // GET: api/products
    //    [HttpGet]
    //    public IActionResult Get()
    //    {
    //        return Ok(_context.Products.ToList());
    //    }

    //    // GET: api/products/{id}
    //    [HttpGet("{id}")]
    //    public IActionResult GetById(int id)
    //    {
    //        var product = _context.Products.FirstOrDefault(p => p.Id == id);
    //        if (product == null)
    //            return NotFound();

    //        return Ok(product);
    //    }
    //    [HttpDelete("{id}")]
    //    public IActionResult Delete(int id)
    //    {
    //        var product = _context.Products.FirstOrDefault(p => p.Id == id);
    //        if (product == null)
    //            return NotFound();
    //        _context.Products.Remove(product);
    //        _context.SaveChanges();
    //        return Ok(product);
    //    }


    //    [HttpPut]
    //    public IActionResult Update([FromBody] Product product)
    //    {
    //        if (!ModelState.IsValid)
    //            return BadRequest(ModelState);

    //        _context.Products.Update(product);
    //        _context.SaveChanges();
    //        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    //    }
    //}

    [Route("api/[controller]")]
    public class ValuesController : ControllerBase
    {
        private readonly ECommerceContext _context;

        public ValuesController(ECommerceContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public IActionResult Get()
        {
            var products = _context.Products
                                   .Include(p => p.Category) // Include Category info
                                   .ToList();
            return Ok(products);
        }

        // GET: api/products/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _context.Products
                .Where(p => p.Id == id)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.Description,
                    Category = new
                    {
                        p.Category.Id,
                        p.Category.Name
                    }
                })
                .FirstOrDefault();

            if (product == null)
                return NotFound();

            return Ok(product);
        } 

        // POST: api/products
        [HttpPost]
        public IActionResult Create([FromBody] Product product)
        {
            // Validate product
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validate category
            var category = _context.Categories.Find(product.CategoryId);
            if (category == null)
                return BadRequest("Invalid CategoryId");

            // Save product
            _context.Products.Add(product);
            _context.SaveChanges();

            // Reload product with selected fields
            var productResult = _context.Products
                .Where(p => p.Id == product.Id)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.Description,
                    Category = new
                    {
                        p.Category.Id,
                        p.Category.Name
                    }
                })
                .FirstOrDefault();

            return CreatedAtAction(nameof(GetById), new { id = product.Id }, productResult);
        }



        // PUT: api/products
        [HttpPut]
        public IActionResult Update([FromBody] Product product)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validate Category
            var category = _context.Categories.Find(product.CategoryId);
            if (category == null)
                return BadRequest("Invalid CategoryId");

            // Update product
            _context.Products.Update(product);
            _context.SaveChanges();

            // Reload product with selected fields
            var productResult = _context.Products
                .Where(p => p.Id == product.Id)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.Description,
                    Category = new
                    {
                        p.Category.Id,
                        p.Category.Name
                    }
                })
                .FirstOrDefault();

            return Ok(productResult);
        }


        // PATCH: api/products/{id}
        [HttpPatch("{id}")]
        public IActionResult Patch(int id, [FromBody] JObject updates)
        {
            if (updates == null)
                return BadRequest();

            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            // Apply updates dynamically
            foreach (var prop in updates.Properties())
            {
                var propertyInfo = typeof(Product).GetProperty(prop.Name);
                if (propertyInfo != null && propertyInfo.CanWrite)
                {
                    var newValue = prop.Value.ToObject(propertyInfo.PropertyType);
                    propertyInfo.SetValue(product, newValue);
                }
            }

            // Validate CategoryId if updated
            if (updates["CategoryId"] != null)
            {
                var category = _context.Categories.Find(product.CategoryId);
                if (category == null)
                    return BadRequest("Invalid CategoryId");
            }

            _context.SaveChanges();

            // Reload product with selected fields
            var productResult = _context.Products
                .Where(p => p.Id == product.Id)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Price,
                    p.Description,
                    Category = new
                    {
                        p.Category.Id,
                        p.Category.Name
                    }
                })
                .FirstOrDefault();

            return Ok(productResult);
        }


        // DELETE: api/products/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            _context.Products.Remove(product);
            _context.SaveChanges();

            return Ok(product);
        }
    }
}
