
using BookRecommendation_Application.Services.Interfaces;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;

namespace BookRecommendation_Application.Functions
{
    public class BookFunctionAPI
    {
        private const string AllowedOrigin =
            "https://book-recommendation-frontend.vercel.app";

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
                "options",
                Route = "books/mood/{mood}")]
            HttpRequestData req,
            string mood)
        {
            if (req.Method.Equals("OPTIONS",
                StringComparison.OrdinalIgnoreCase))
            {
                var preflight = req.CreateResponse(HttpStatusCode.NoContent);
                AddCorsHeaders(req, preflight);
                return preflight;
            }

            if (string.IsNullOrWhiteSpace(mood))
            {
                var errorResponse =
                    req.CreateResponse(HttpStatusCode.BadRequest);

                AddCorsHeaders(req, errorResponse);

                await errorResponse.WriteAsJsonAsync(
                    new { Message = "Mood parameter is required." });

                return errorResponse;
            }

            var result = await _bookService.GetByMood(mood);

            var response = req.CreateResponse(
                result.IsSuccess
                    ? HttpStatusCode.OK
                    : HttpStatusCode.NotFound);

            AddCorsHeaders(req, response);
            await response.WriteAsJsonAsync(result);

            return response;
        }

        [Function("GetBookByGenre")]
        public async Task<HttpResponseData> GetBookByGenre(
            [HttpTrigger(
                AuthorizationLevel.Anonymous,
                "get",
                "options",
                Route = "books/genre/{genre}")]
            HttpRequestData req,
            string genre)
        {
            if (req.Method.Equals("OPTIONS",
                StringComparison.OrdinalIgnoreCase))
            {
                var preflight = req.CreateResponse(HttpStatusCode.NoContent);
                AddCorsHeaders(req, preflight);
                return preflight;
            }

            if (string.IsNullOrWhiteSpace(genre))
            {
                var errorResponse =
                    req.CreateResponse(HttpStatusCode.BadRequest);

                AddCorsHeaders(req, errorResponse);

                await errorResponse.WriteAsJsonAsync(
                    new { Message = "Genre parameter is required." });

                return errorResponse;
            }

            var result = await _bookService.GetByGenre(genre);

            var response = req.CreateResponse(
                result.IsSuccess
                    ? HttpStatusCode.OK
                    : HttpStatusCode.NotFound);

            AddCorsHeaders(req, response);
            await response.WriteAsJsonAsync(result);

            return response;
        }

        private static void AddCorsHeaders(
            HttpRequestData req,
            HttpResponseData response)
        {
            if (req.Headers.TryGetValues("Origin", out var origins))
            {
                var origin = origins.FirstOrDefault();

                if (origin == AllowedOrigin)
                {
                    response.Headers.Add(
                        "Access-Control-Allow-Origin", AllowedOrigin);

                    response.Headers.Add(
                        "Access-Control-Allow-Methods", "GET, OPTIONS");

                    response.Headers.Add(
                        "Access-Control-Allow-Headers",
                        "Content-Type, Authorization");

                    response.Headers.Add("Vary", "Origin");
                }
            }
        }
    }
}
