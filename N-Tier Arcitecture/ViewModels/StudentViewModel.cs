using System.ComponentModel.DataAnnotations;

namespace N_Tier_Arcitecture.Entities
{
    public class StudentViewModel
    {
        [Required]
        public Guid StudentId { get; set; }
        [Required]
        public string? StudentName { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        public int Standard { get; set; }
    }
}
