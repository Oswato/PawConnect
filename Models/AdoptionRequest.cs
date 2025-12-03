using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PawConnect.Models
{
    public class AdoptionRequest
    {
        [Key]
        public int RequestId { get; set; }

        [Required]
        public int AnimalId { get; set; }

        [Required]
        public int AdopterId { get; set; }

        [Required]
        public int ShelterId { get; set; }

        [Required]
        [StringLength(500)]
        public string Message { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } // "Pending", "Approved", "Rejected"

        public DateTime RequestDate { get; set; }

        public DateTime? ResponseDate { get; set; }

        [StringLength(500)]
        public string ShelterResponse { get; set; }

        // Navigation Properties (Ensure Pet and User models exist)
        [ForeignKey("AnimalId")]
        public virtual Pet Pet { get; set; }

        [ForeignKey("AdopterId")]
        public virtual User Adopter { get; set; }

        [ForeignKey("ShelterId")]
        public virtual User Shelter { get; set; }
    }
}