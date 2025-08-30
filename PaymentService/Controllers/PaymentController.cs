using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaymentService.Models;
//using PaymentService.Models;

namespace PaymentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly PaymentContext _context;
        public PaymentController(PaymentContext context)
        {
            _context = context;
        }
        [HttpGet("")]
        public async Task<ActionResult> getAll()
        {
            var payments = await _context.Payments.ToListAsync();
            return Ok(payments);
        }

       
    }
}