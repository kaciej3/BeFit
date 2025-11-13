using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class Mix
    {
        public int Id { get; set; }

        public int TypyId { get; set; }
        public virtual Typy? Typy { get; set; }


        public int SesjeId { get; set; }
        public virtual Sesje? Sesje { get; set; }


        [Required]

        public float Weight { get; set; }


        [Required]

        public int Series { get; set; }

 
        [Required]

        public int Reps { get; set; }
    }
}