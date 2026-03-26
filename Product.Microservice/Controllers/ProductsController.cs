using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Product.Microservice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        List<Models.Product> products = new List<Models.Product>();

        // GET: api/<ProductsController>
        [HttpGet]
        public IEnumerable<Models.Product> Get()
        {
            return products.AsEnumerable();
        }

        // GET api/<CustomersController>/5
        [HttpGet("{id}")]
        public Models.Product? Get(int id)
        {
            return products.Where(x => x.Id == id).FirstOrDefault();
        }

        // POST api/<CustomersController>
        [HttpPost]
        public void Post([FromBody] Models.Product value)
        {
            products.Add(new Models.Product() { Id = value.Id, Name = value.Name });
        }

        // PUT api/<CustomersController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Models.Product value)
        {
            var oProduct = products.Where(x => x.Id == id).FirstOrDefault();
            if (oProduct != null)
            {
                oProduct.Name = value.Name;
                oProduct.Price = value.Price;
                products.Add(oProduct);
            }
        }

        // DELETE api/<CustomersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            var oProduct = products.Where(x => x.Id == id).FirstOrDefault();
            if (oProduct != null)
            {
                products.Remove(oProduct);
            }
            
        }
    }
}
