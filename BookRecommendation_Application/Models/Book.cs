using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookRecommendation_Application.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string BookName { get; set; }
        public string AuthorName { get; set; }
        public int ReleaseYear { get; set; }
        public decimal Rating { get; set; }
        public string Genres { get; set; }
        public string Moods { get; set; }
    }
}
