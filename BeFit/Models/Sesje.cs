using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class Sesje
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Start treningu")]
        public DateTime Start { get; set; }

        [Required]
        [Display(Name = "Koniec treningu")]
        public DateTime End { get; set; }

       
    }
}