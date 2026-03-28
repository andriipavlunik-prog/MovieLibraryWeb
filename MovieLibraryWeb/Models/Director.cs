using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MovieLibraryWeb.Models
{
    public class Director
    {
        public int DirectorId { get; set; }
        [Required(ErrorMessage = "Ім'я режисера обов'язкове")]
        public string Name { get; set; }
        public virtual ICollection<Movie>? Movies { get; set; }
    }
}