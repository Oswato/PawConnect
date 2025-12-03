using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;



namespace PawConnect.Models
{
    public class Pet
    {
       public int Id { get; set; }
        public int UserId { get; set; }
        public string PetName { get; set; }
        public string PetType { get; set; } // Dog, Cat, Bird, etc.
        public string Breed { get; set; }
        public int Age { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public string ImageUrl { get; set; }
        public DateTime DatePosted { get; set; }
        public bool IsAdopted { get; set; }
        public string Status { get; set; } // Available, Adopted, Out of Stock
        public int AvailableCount { get; set; } 

    }
}