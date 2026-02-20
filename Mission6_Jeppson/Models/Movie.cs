using System.ComponentModel.DataAnnotations;

namespace Mission6_Jeppson.Models
{
    /// <summary>
    /// Represents a movie in Joel Hilton's film collection.
    /// Matches the JoelHiltonMovieCollection database schema.
    /// </summary>
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }

        public int? CategoryId { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        public required string Title { get; set; }

        [Required(ErrorMessage = "Year is required.")]
        [Range(1888, int.MaxValue, ErrorMessage = "Year must be 1888 or later (first movie ever made).")]
        public int Year { get; set; }

        public string? Director { get; set; }

        public string? Rating { get; set; }

        [Required(ErrorMessage = "Edited is required.")]
        public bool Edited { get; set; }

        public string? LentTo { get; set; }

        [Required(ErrorMessage = "Copied to Plex is required.")]
        public bool CopiedToPlex { get; set; }

        [StringLength(25)]
        public string? Notes { get; set; }

        // Navigation property for category
        public Category? Category { get; set; }
    }
}
