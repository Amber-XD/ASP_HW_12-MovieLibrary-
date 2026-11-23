using System.ComponentModel.DataAnnotations;

namespace UI.Contracts
{
    public class CreateMovieRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int ReleaseYear { get; set; }
        public string Genre { get; set; }
        public string Director { get; set; }
        public string PosterUrl { get; set; }
        public string MovieUrl { get; set; }
        public string Keyword { get; set; }
        public string Country { get; set; }

    }
}
