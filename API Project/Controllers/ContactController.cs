using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        // GET: api/<ContactController>
        [HttpGet]
        public ActionResult<List<Contact>> Get()
        {
            return Ok(ContactData.contacts);
        }

        // GET api/<ContactController>/5
        [HttpGet("{id}")]
        public ActionResult<Contact> GetById(string id)
        {

            Contact contact = ContactData.contacts.FirstOrDefault(contact => contact.Id == id);
            if (contact == null)
                return NotFound();
            return Ok(contact);
        }

        // POST api/<ContactController>
        [HttpPost]
        public ActionResult<Contact> Post([FromBody] Contact contact)
        {

            ContactData.contacts.Add(contact);

            return CreatedAtAction(
                nameof(GetById),
                new { id = contact.Id },
                contact);
        }

        //// PUT api/<ContactController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE api/<ContactController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
