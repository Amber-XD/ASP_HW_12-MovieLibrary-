using System.ComponentModel.DataAnnotations;

namespace UI.Contracts
{
    public class UpdateMovieRequest
    {
        [Required(ErrorMessage = "Movie name is required.")]
        [StringLength(100, ErrorMessage = "Movie name cannot exceed 100 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Release date is required.")]
        public DateTime ReleaseDate { get; set; }

        [Required(ErrorMessage = "Genre is required.")]
        [StringLength(50, ErrorMessage = "Genre cannot exceed 50 characters.")]
        public string Genre { get; set; }

        [Required(ErrorMessage = "Director is required.")]
        [StringLength(100, ErrorMessage = "Director cannot exceed 100 characters.")]
        public string Director { get; set; }

        [StringLength(500, ErrorMessage = "Poster URL cannot exceed 500 characters.")]
        public string PosterUrl { get; set; }

        [StringLength(500, ErrorMessage = "Movie URL cannot exceed 500 characters.")]
        public string MovieUrl { get; set; }

        [Required(ErrorMessage = "Keyword is required.")]
        [StringLength(100, ErrorMessage = "Keyword cannot exceed 100 characters.")]
        public string Keyword { get; set; }

        [Required(ErrorMessage = "Country is required.")]
        [StringLength(100, ErrorMessage = "Country cannot exceed 100 characters.")]
        public string Country { get; set; }
    }
}
