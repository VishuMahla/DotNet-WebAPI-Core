using DependencyInjection.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DependencyInjection.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountController : ControllerBase
    {
        private readonly IDiscount _iDiscount;
        private readonly IDiscount _iDiscount2;

        public DiscountController(IDiscount discount, IDiscount discount2)
        {
            _iDiscount = discount;
            _iDiscount2 = discount2;

        }

        [HttpGet]
        public IActionResult getDiscount(int amount)
        {
            double bonus = _iDiscount.DiscountAmount(amount);
            double bonus2 = _iDiscount2.DiscountAmount2(amount);
            return Ok( new { Bonus = bonus, Bonus2 = bonus2});
        }

        [HttpGet("Discount2")]

        public IActionResult getDiscount2(double amount)
        {
            double bonus = _iDiscount.DiscountAmount2(amount);
            return Ok(new {DiscountedAmount = bonus });
        }



    }
}
