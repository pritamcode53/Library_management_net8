using Microsoft.AspNetCore.Http;

namespace backend.DTOs
{
    public class BookCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int PublishedYear { get; set; }
        public IFormFile? CoverImage { get; set; } 
    }
}
