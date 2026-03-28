using System.ComponentModel.DataAnnotations;

namespace MovieLibraryWeb.Models
{
    public class Movie
    {
        public int MovieId { get; set; }
        [Required(ErrorMessage = "Назва фільму обов'язкова")]
        public string Title { get; set; }
        [Range(1888, 2026)]
        public int ReleaseYear { get; set; }
        [Range(1, 10)]
        public int Rating { get; set; }

        public int GenreId { get; set; }
        public int DirectorId { get; set; }

        public virtual Genre? Genre { get; set; }
        public virtual Director? Director { get; set; }
    }
}