namespace backend.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int PublishedYear { get; set; }
        public int AddedByUserId { get; set; }

        // New property to store the cover image directly in the database
        public byte[]? CoverImage { get; set; }
    }
}
