using System.ComponentModel.DataAnnotations;

namespace Mission6_Jeppson.Models
{
    /// <summary>
    /// Represents a movie category in Joel's collection.
    /// </summary>
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        public required string CategoryName { get; set; }

        // Navigation property for movies in this category
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}
