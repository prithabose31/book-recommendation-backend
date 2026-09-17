using BookRecommendation_Application.Services.Interfaces;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;

namespace BookRecommendation_Application.Functions
{
    public class BookFunctionAPI
    {
        private readonly IBookService _bookService;
        private readonly ILogger<BookFunctionAPI> _logger;

        public BookFunctionAPI(
            IBookService bookService,
            ILogger<BookFunctionAPI> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        [Function("GetBookByMood")]
        public async Task<HttpResponseData> GetBookByMood(
            [HttpTrigger(
                AuthorizationLevel.Anonymous,
                "get",
                Route = "books/mood/{mood}")]
            HttpRequestData req,
            string mood)
        {
            if (string.IsNullOrWhiteSpace(mood))
            {
                var errorResponse =
                    req.CreateResponse(HttpStatusCode.BadRequest);

                await errorResponse.WriteAsJsonAsync(
                    new { Message = "Mood parameter is required." });

                return errorResponse;
            }

            var result = await _bookService.GetByMood(mood);

            var response = req.CreateResponse(
                result.IsSuccess
                    ? HttpStatusCode.OK
                    : HttpStatusCode.NotFound);

            await response.WriteAsJsonAsync(result);

            return response;
        }

        [Function("GetBookByGenre")]
        public async Task<HttpResponseData> GetBookByGenre(
            [HttpTrigger(
                AuthorizationLevel.Anonymous,
                "get",
                Route = "books/genre/{genre}")]
            HttpRequestData req,
            string genre)
        {
            if (string.IsNullOrWhiteSpace(genre))
            {
                var errorResponse =
                    req.CreateResponse(HttpStatusCode.BadRequest);

                await errorResponse.WriteAsJsonAsync(
                    new { Message = "Genre parameter is required." });

                return errorResponse;
            }

            var result = await _bookService.GetByGenre(genre);

            var response = req.CreateResponse(
                result.IsSuccess
                    ? HttpStatusCode.OK
                    : HttpStatusCode.NotFound);

            await response.WriteAsJsonAsync(result);

            return response;
        }
    }
}