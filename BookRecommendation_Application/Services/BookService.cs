using BookRecommendation_Application.Data;
using BookRecommendation_Application.Models;
using BookRecommendation_Application.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookRecommendation_Application.Services
{
    public class BookService : IBookService
    {
        private readonly AppDbContext _context;
        public BookService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Result> GetByMood(string mood)
        {
            try
            {
                var book = await _context.Books.Where(b => b.Moods.Contains(mood)).OrderBy(x => Guid.NewGuid()).FirstOrDefaultAsync();
                if (book == null)
                {
                    return new Result { IsSuccess = false, Data = null, Message = "No book found" };
                }
                return new Result { IsSuccess = true, Data = book, Message = "Book found" };
            }
            catch (Exception ex)
            {
                return new Result { IsSuccess = false, Data = null, Message = $"An error occurred: {ex.Message}" };
            }
        }
        public async Task<Result> GetByGenre(string genre)
        {
            try
            {
                var book = await _context.Books.Where(b => b.Genres.Contains(genre)).OrderBy(x => Guid.NewGuid()).FirstOrDefaultAsync();
                if (book == null)
                {
                    return new Result { IsSuccess = false, Data = null, Message = "No book found" };
                }
                return new Result { IsSuccess = true, Data = book, Message = "Book found" };
            }
            catch (Exception ex)
            {
                return new Result { IsSuccess = false, Data = null, Message = $"An error occurred: {ex.Message}" };
            }
        }
    }
}
