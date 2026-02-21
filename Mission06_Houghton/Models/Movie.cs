using System.ComponentModel.DataAnnotations;

namespace Mission06_Houghton.Models
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }

        public int CategoryId { get; set; }   // changed from string Category

        [Required]
        public required string Title { get; set; }

        [Required]
        [Range(1888, 3000, ErrorMessage = "Year must be 1888 or later.")]
        public int Year { get; set; }

        public string? Director { get; set; }

        public string? Rating { get; set; }

        [Required]
        public bool Edited { get; set; }

        public string? LentTo { get; set; }

        [Required]
        public bool CopiedToPlex { get; set; }

        [MaxLength(25)]
        public string? Notes { get; set; }
    }
}