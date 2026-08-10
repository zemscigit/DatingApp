using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using API.Data;
using API.DTO;
using API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    public class AccountController(AppDbContext context):BaseApiController
    {
        [HttpPost("register")]
        public async Task<ActionResult<AppUser>> Register(RegisterDTO registerDto)
        {
            if(await EmailExists(registerDto.Email))
            {
                return BadRequest("Email already exists");
            }
            var hmac = new HMACSHA512();
            var user = new AppUser
            {
                DisplayName=registerDto.DisplayName,
                Email=registerDto.Email,
                PasswordHash=hmac.ComputeHash(Encoding.UTF8.GetBytes(registerDto.Password)),
                PasswordSalt=hmac.Key
            };
            context.Users.Add(user);
            await context.SaveChangesAsync();
            return user;
        }
        private async Task<bool> EmailExists(string email)
        {
            return await context.Users.AnyAsync(u=>u.Email==email);
        }
    }
}
