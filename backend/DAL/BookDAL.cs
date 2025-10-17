// DAL/BookDAL.cs
using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.DAL
{
    public class BookDAL
    {
        private readonly AppDbContext _context;

        public BookDAL(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Book> AddBookAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book;
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _context.Books.FindAsync(id);
        }

        public async Task DeleteBookAsync(Book book)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Book>> GetAllBooksAsync()
        {
            return await _context.Books.ToListAsync();
        }

        public async Task<List<Book>> GetBooksByUserAsync(int userId)
        {
            return await _context.Books
                .Where(b => b.AddedByUserId == userId)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }


        // DAL/BookDAL.cs
        public async Task<Book?> SearchBookByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            return await _context.Books
                .FirstOrDefaultAsync(b => EF.Functions.Like(b.Title, $"%{name}%"));
        }

    }
}
