
using System.ComponentModel.DataAnnotations;

namespace SSD_LAB1.Models
{
    public class Company
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public required string Name { get; set; }

        [Required]
        [Range(0, 200)]
        [Display(Name = "Years In Business")]
        public int YearsInBusiness { get; set; }

        [Required]
        [Url]
        [StringLength(2048)]
        public required string Website { get; set; }

        [StringLength(50)]
        public string? Province { get; set; }
    }
}
