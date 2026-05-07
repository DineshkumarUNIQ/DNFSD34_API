using DNFSD34_API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace DNFSD34_API.Controllers
{
    [Route("Api/[Controller]")]
    
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ApplicationDbContext ctx;
        public CustomerController( ApplicationDbContext ctx)
        {
            this.ctx = ctx;
        }
        [Route("All")]
        [HttpGet]
        public async Task< IActionResult> ReadCustomer() 
        {
            var customers = await ctx.Information.ToListAsync();
            return Ok(customers);
        }
        [Route("Five")]
        [HttpGet]
        public IActionResult ReadCustomerFive() 
        {
            var customers = ctx.Information.Take(5).ToList();
            return Ok(customers);
        }
        [Route("RemoveCustomer")]
        [HttpDelete]
        public IActionResult DeleteCUstomer(long mobile)
        {
            var customer = ctx.Information.SingleOrDefault(x=>x.ApplicantMobile==mobile);
            if (customer != null)
            {
                ctx.Information.Remove(customer);
                ctx.SaveChanges();
                return Ok("Deleted Scuuessfully !!");
            }
            else return NotFound("given mobile number is not existed ");
        }
       
        [HttpPost("NewCustomer")]
        public IActionResult CreateCustomer(Information info)
        {
            if (!ModelState.IsValid)
                return BadRequest();

             ctx.Information.Add(info);
            ctx.SaveChanges();
             
            return Ok();
        }

        [HttpPut("UpdateCustomer")]
        public async Task <IActionResult> EditCustomer(Information info) 
        {

            if (!ModelState.IsValid)
                return BadRequest();

            ctx.Information.Update(info);
         await   ctx.SaveChangesAsync();

            return Ok("Updated Successfully");
        }
    }
}
