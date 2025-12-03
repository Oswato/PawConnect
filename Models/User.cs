using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PawConnect.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // Adopter, Shelter, Admin
        public DateTime CreatedDate { get; set; }

        // Password reset fields
        public string ResetToken { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }

    }
}