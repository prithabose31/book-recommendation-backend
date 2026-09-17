using BookRecommendation_Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookRecommendation_Application.Services.Interfaces
{
    public interface IBookService
    {
        public Task<Result> GetByMood(string mood);
        public Task<Result> GetByGenre(string genre);
    }
}
