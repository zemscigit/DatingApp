using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Antiforgery;

namespace API.DTO
{
    public class RegisterDTO
    {
        [Required]
        [EmailAddress]
        public  string Email { get; set; }
        [Required]
        public  string DisplayName { get; set; }
        [Required]
        [MinLength(4)]
        public  string Password { get; set; }

    }
}