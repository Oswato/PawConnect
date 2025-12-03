using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PawConnect.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Message { get; set; }
        public string NotificationType { get; set; } // e.g., "AdoptionApproved"
        public bool IsRead { get; set; }
        public DateTime DateCreated { get; set; }
    }
}