using System;
using System.ComponentModel.DataAnnotations;

namespace VampireCovenTracker.Models
{
    public class Vampire
    {
        
        public int Id { get; set; }

        
        [Required(ErrorMessage = "Full Name is required.")]
        public string FullName { get; set; }

        
        [Range(1000, 2025, ErrorMessage = "Birth Year must be between 1000 and 2025.")]
        public int BirthYear { get; set; }

        
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime DateTurned { get; set; }

       
        public BloodTypePreference BloodTypePreference { get; set; }

        
        public int CovenId { get; set; }

        // foreign key
        public Coven Coven { get; set; }
    }
}