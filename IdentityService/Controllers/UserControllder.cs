using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IdentityService.Models;
using IdentityService.DTO;
using EbayProject.Api.Helpers;
using Microsoft.AspNetCore.Authorization;
//using OrderService.Models;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserContext _context;
        private readonly JwtAuthService _jwtAuthService;
        public UserController(UserContext context, JwtAuthService jwtAuthService)
        {
            _context = context;
            _jwtAuthService = jwtAuthService;
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            var models = await _context.Users.ToListAsync();
            return Ok(models);
        }

        [HttpPost("Register")]
        public async Task<ActionResult> Register(UserRegisterDTO user)
        {
            var userCheck = await _context.Users.FirstOrDefaultAsync(x => x.Username == user.Username || x.Email == user.Email);
            if (userCheck != null)
            {
                return BadRequest("Username or email already exists");
            }
            var newUser = new User
            {
                Username = user.Username,
                Email = user.Email,
                PasswordHash = PasswordHelper.HashPassword(user.Password)
            };

            UserRole userRole = new UserRole();
            userRole.RoleId = 2; //2 là customer
            userRole.CreateAt = DateTime.Now;
            //Add tham chiếu
            newUser.UserRoles.Add(userRole);
            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();
            return Ok(user);
        }

        [HttpPost("Login")]
        public async Task<ActionResult> Login([FromBody] UserLoginDTO user)
        {
            //Check username or email 
            var userCheck = await _context.Users.FirstOrDefaultAsync(x => x.Username == user.UserNameOrEmail || x.Email == user.UserNameOrEmail);
            if (userCheck == null)
            {
                return BadRequest("Username or email not found");
            }
            //Nếu pass được username email sẽ check tiếp password bằng hàm verify
            if (!PasswordHelper.VerifyPassword(user.Password, userCheck.PasswordHash))
            {
                return BadRequest("Password is incorrect");
            }

            //tạo token
            //lấy thông tin jwt service từ DI
            var token = _jwtAuthService.GenerateToken(userCheck);
            return Ok(token);
        }


        [HttpPost("GetUserId")]
        [Authorize]
        public async Task<ActionResult> GetUserId()
        {
            try
            {
                var authHeader = Request.Headers["Authorization"].ToString();
                if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                {
                    return BadRequest("Invalid token");
                }
                authHeader = authHeader.Substring("Bearer ".Length).Trim();
                string userName = _jwtAuthService.DecodePayloadToken(authHeader);
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Username == userName);
                if (user != null)
                {
                    return Ok(user.Id);
                }
                return BadRequest("Invalid token");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
     


    }
}