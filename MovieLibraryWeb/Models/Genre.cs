using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MovieLibraryWeb.Models
{
    public class Genre
    {
        public int GenreId { get; set; }
        [Required(ErrorMessage = "Назва жанру обов'язкова")]
        public string Name { get; set; }
        public virtual ICollection<Movie>? Movies { get; set; }
    }
}