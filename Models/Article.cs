using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PawConnect.Models
{
    public class Article
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Category { get; set; }
        public DateTime DatePosted { get; set; }

    }
}