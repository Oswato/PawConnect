using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PawConnect.Models
{
    public class LostPet
    {

        public int Id { get; set; }
        public int UserId { get; set; }
        public string PetName { get; set; }
        public string PetType { get; set; } // Dog, Cat, Bird, Fish, Bunny
        public string Breed { get; set; }
        public string Description { get; set; }
        public string LastSeenLocation { get; set; }
        public DateTime DateLost { get; set; }
        public DateTime DatePosted { get; set; }
        public string ImageUrl { get; set; }
        public string Status { get; set; } // Missing, Found, Returned
        public string FounderName { get; set; }
        public string FounderEmail { get; set; }
        public string FounderPhone { get; set; }



    }


}