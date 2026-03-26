using Customer.Microservice.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Customer.Microservice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        List<Models.Customer> customers = new List<Models.Customer>();
        // GET: api/<CustomersController>
        [HttpGet]
        public IEnumerable<Models.Customer> Get()
        {
            return customers.AsEnumerable();
        }

        // GET api/<CustomersController>/5
        [HttpGet("{id}")]
        public Models.Customer? Get(int id)
        {
            return customers.Where(x=>x.Id == id).FirstOrDefault();
        }

        // POST api/<CustomersController>
        [HttpPost]
        public void Post([FromBody] Models.Customer value)
        {
            customers.Add(new Models.Customer() { Id = value.Id, Name = value.Name });
        }

        // PUT api/<CustomersController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Models.Customer value)
        {
            var oCustomer = customers.Where(x => x.Id == id).FirstOrDefault();
            if (oCustomer != null) 
            {
                oCustomer.Name = value.Name;
            }
        }

        // DELETE api/<CustomersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            var oCustomer = customers.Where(x => x.Id == id).FirstOrDefault();
            if (oCustomer != null)
            {
                customers.Remove(oCustomer);
            }
        }
    }
}
