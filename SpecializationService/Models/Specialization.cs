using System.ComponentModel.DataAnnotations;

namespace SpecializationService.Models
{
    public class Specialization
    {


        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [Url]
        public string ImageUrl { get; set; }
    }
}

