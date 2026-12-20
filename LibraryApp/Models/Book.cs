using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApp.Models
{
    public class Book
    {

        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public int PublicationYear { get; set; }

        public bool IsAvailable { get; set; }

        public decimal Price { get; set; }

        public int AuthorId { get; set; }

        public int GenreId { get; set; }

        public virtual Author? Author { get; set; }

        public virtual Genre? Genre { get; set; }

        public override string ToString()

        {

            return $"{Title} ({PublicationYear}) - ${Price}, {(IsAvailable ? "Available" : "Not Available")}";

        }

    }
}
