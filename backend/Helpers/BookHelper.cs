// Helpers/BookHelper.cs
using backend.DAL;
using backend.DTOs;
using backend.Models;

namespace backend.Helpers
{
    public class BookHelper
    {
        private readonly BookDAL _bookDAL;

        public BookHelper(BookDAL bookDAL)
        {
            _bookDAL = bookDAL;
        }

        public async Task<Book> AddBookAsync(BookCreateDto dto, int userId)
        {
            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                PublishedYear = dto.PublishedYear,
                AddedByUserId = userId
            };

            if (dto.CoverImage != null && dto.CoverImage.Length > 0)
            {
                using var memoryStream = new MemoryStream();
                await dto.CoverImage.CopyToAsync(memoryStream);
                book.CoverImage = memoryStream.ToArray();
            }

            return await _bookDAL.AddBookAsync(book);
        }

        public async Task<Book?> UpdateBookAsync(Book book, BookUpdateDto dto)
        {
            if (!string.IsNullOrEmpty(dto.Title)) book.Title = dto.Title;
            if (!string.IsNullOrEmpty(dto.Author)) book.Author = dto.Author;
            if (dto.PublishedYear.HasValue) book.PublishedYear = dto.PublishedYear.Value;

            if (dto.CoverImage != null && dto.CoverImage.Length > 0)
            {
                using var memoryStream = new MemoryStream();
                await dto.CoverImage.CopyToAsync(memoryStream);
                book.CoverImage = memoryStream.ToArray();
            }

            await _bookDAL.SaveChangesAsync();
            return book;
        }

        public async Task<Book?> SearchBookByName(string name)
        {
            // Call DAL and get a single book
            var book = await _bookDAL.SearchBookByName(name);
            return book;
        }

        public async Task DeleteBookAsync(Book book)
        {
            await _bookDAL.DeleteBookAsync(book);
        }

        public async Task<List<Book>> GetAllBooksAsync()
        {
            return await _bookDAL.GetAllBooksAsync();
        }

        public async Task<List<Book>> GetBooksByUserAsync(int userId)
        {
            return await _bookDAL.GetBooksByUserAsync(userId);
        }
    }
}
