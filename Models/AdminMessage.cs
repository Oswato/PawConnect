using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PawConnect.Models
{
    public class AdminMessage
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public string Category { get; set; } // Lost Pet Report, Post Approval, Complaint, Question
        public string Status { get; set; } // Pending, In Progress, Resolved
        public DateTime DateSent { get; set; }
        public DateTime? DateResponded { get; set; }
        public string AdminResponse { get; set; }
        public bool IsRead { get; set; }
    }
}