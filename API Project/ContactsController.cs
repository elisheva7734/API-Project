//using Microsoft.AspNetCore.Mvc;

//namespace API_Project;

//[ApiController]
//[Route("api/[controller]")]
//public class ContactsController : ControllerBase
//{
//    [HttpGet]
//    public ActionResult<List<Contact>> GetAll()
//    {
//        return Ok(ContactData.Contacts);
//    }

//    [HttpGet("{id}")]
//    public ActionResult<Contact> GetById(string id)
//    {
//        var contact = ContactData.Contacts.FirstOrDefault(contact => contact.Id == id);

//        if (contact is null)
//        {
//            return NotFound();
//        }

//        return Ok(contact);
//    }
//}
