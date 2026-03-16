using BackendLab1.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BackendLab1.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class testController : ControllerBase
    {
        [HttpPost("items")]
        public async Task<IActionResult> CreateItem([FromBody]ItemDto item)
        {
            Console.WriteLine($"{item.PriceWithTax}");
            return Ok(item);
        }
    }
}
