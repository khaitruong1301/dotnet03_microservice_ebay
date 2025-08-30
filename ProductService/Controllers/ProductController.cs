//Tạo controller api: api-controller
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductService.Models;

namespace ProductService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductDBContext _context;

        public ProductController(ProductDBContext context)
        {
            _context = context;
        }

        [HttpGet("getall")]
        public async Task<ActionResult> GetAll()
        {
            var products = await _context.Products.ToListAsync();
            return Ok(products.Skip(0).Take(10));
        }

    
    }
}