using Microsoft.AspNetCore.Mvc;

namespace REST_API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class WarehouseController : ControllerBase
    {
        private readonly ShopContext _context;

        //Get
        //Post
        //Put
        //Delete

        public WarehouseController(ShopContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAllProducts()
        {
            return Ok(_context.Products.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpPost]
        public IActionResult CreateProduct(Product product)
        {
            if (product.Id == 0)
            {
                _context.Products.Add(product);
            }
            else
            {
                var productFromDB = _context.Products.Find(product.Id);
                if(productFromDB == null)
                {
                    return NotFound();
                }
                productFromDB = product;
            }
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        [HttpPut]
        public IActionResult Update(int id, Product updatedProduct)
        {
            var existing = _context.Products.Find(id);

            if (existing ==null) return NotFound();

            existing.Typ = updatedProduct.Typ;
            existing.Marka = updatedProduct.Marka;
            existing.Nazwa = updatedProduct.Nazwa;
            existing.Cena = updatedProduct.Cena;
            existing.CenaZakupu = updatedProduct.CenaZakupu;
            existing.Ilosc = updatedProduct.Ilosc;
            existing.DataZakupu = updatedProduct.DataZakupu;
            existing.Dostawca = updatedProduct.Dostawca;


            _context.SaveChanges();

            return Ok(updatedProduct);
        }

        [HttpDelete]
        public IActionResult DeleteProduct(int id) 
        {
            var prod = _context.Products.Find(id);

            if(prod == null) return NotFound();

            _context.Products.Remove(prod);
            _context.SaveChanges();

            return Ok(NoContent());
        }

        /*
        [HttpHead]
        public IActionResult Exists(int id)
        { }
        [HttpPatch("{id}")]
        public IActionResult UpdatePartial(int id, JsonConfigurationExtensions<Product> patch)
        { }
        [HttpHead]
        public IActionResult y() 
        {

        }
        [HttpOptions]
        public IActionResult () UIBG 
        {

        }
        */
    }
}
