using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace API.Controllers
{
    [Route("api/[controller]")]
    public class MembersController(AppDbContext context) : Controller
    {
        [HttpGet]
        public async Task< ActionResult<List<AppUser>>> GetMembers()
        {
            var member = await context.Users.ToListAsync();
            return member;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<AppUser>>GetMember(string id)
        {
            var member =await context.Users.FindAsync(id);
            if (member == null)
            {
                return NotFound();
            }
            return member;
        }
    }
}