using LoginRegisterAPI.Data;
using LoginRegisterAPI.DTOs;
using LoginRegisterAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace LoginRegisterAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
   
    public class AuthController : ControllerBase
    {

        private readonly AppDbContext _context; // Dependency Injection

        public AuthController(AppDbContext context)
        {
            _context = context;   //_context is store the database object
        }

        // Register
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var exists = await _context.Users.AnyAsync(x => x.Email == dto.Email);  // It return true or false.

            if (exists)
            {
                return BadRequest(new
                {
                    message = "Email already exists"
                });
            }

            var user = new User    //Creating object from requested json
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            _context.Users.Add(user);  //it allows us to communicate to the SQl server
            await _context.SaveChangesAsync();  // It save the data into database  

            return Ok(new
            {
                message = "Registration Successful"
            });
        }
        // Login
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (user == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid Email or Password"
                });
            }

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);

            if (!isPasswordValid)
            {
                return Unauthorized(new
                {
                    message = "Invalid Email or Password"
                });
            }

            return Ok(new
            {
                message = "Login Successful",
                user.Id,
                user.Name,
                user.Email
            });
        }
    }
}
