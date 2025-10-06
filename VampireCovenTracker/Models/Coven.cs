using System;
using System.Collections.Generic; 
using System.ComponentModel.DataAnnotations;

namespace VampireCovenTracker.Models
{
    public class Coven
    {
        
        public int Id { get; set; }

        
        [Required(ErrorMessage = "Coven Name is required.")]
        public string Name { get; set; }

        
        [Required(ErrorMessage = "City is required.")]
        public string City { get; set; }

        
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Founded { get; set; }

       //collections of all vampires
        public ICollection<Vampire> Vampires { get; set; } = new List<Vampire>();
    }
}