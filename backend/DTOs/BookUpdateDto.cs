using Microsoft.AspNetCore.Http;

namespace backend.DTOs
{
    public class BookUpdateDto
    {
        public string? Title { get; set; }
        public string? Author { get; set; }
        public int? PublishedYear { get; set; }
        public IFormFile? CoverImage { get; set; } // optional
    }
}
