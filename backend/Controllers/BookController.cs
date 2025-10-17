// Controllers/BookController.cs
using backend.DTOs;
using backend.Helpers;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BookController : ControllerBase
    {
        private readonly BookHelper _bookHelper;

        public BookController(BookHelper bookHelper)
        {
            _bookHelper = bookHelper;
        }

        [HttpPost("add")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddBook([FromForm] BookCreateDto dto)
        {
            if (dto == null) return BadRequest();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var book = await _bookHelper.AddBookAsync(dto, userId);

            return Ok(book);
        }

        [HttpPut("update/{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateBook(int id, [FromForm] BookUpdateDto dto)
        {
            var book = await _bookHelper.GetBooksByUserAsync(int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!));
            var existingBook = book.FirstOrDefault(b => b.Id == id);
            if (existingBook == null) return NotFound();

            var updatedBook = await _bookHelper.UpdateBookAsync(existingBook, dto);
            return Ok(updatedBook);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var book = (await _bookHelper.GetBooksByUserAsync(userId)).FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound();

            await _bookHelper.DeleteBookAsync(book);
            return Ok(new { message = "Book deleted successfully" });
        }

        [AllowAnonymous]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllBooks()
        {
            var books = await _bookHelper.GetAllBooksAsync();
            var result = books.Select(b => new
            {
                b.Id,
                b.Title,
                b.Author,
                b.PublishedYear,
                CoverImageBase64 = b.CoverImage != null ? Convert.ToBase64String(b.CoverImage) : null
            });
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("search")]
        public async Task<IActionResult> SearchBookByName(string name)
        {
            var book = await _bookHelper.SearchBookByName(name);
            if (book == null)
                return NotFound("Book not found.");

            var bookDto = new
            {
                id = book.Id,
                title = book.Title,
                author = book.Author,
                publishedYear = book.PublishedYear,
                CoverImageBase64 = book.CoverImage != null ? Convert.ToBase64String(book.CoverImage) : null
            };

            return Ok(book);
        }


        [HttpGet("mybooks")]
        public async Task<IActionResult> GetMyBooks()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var books = await _bookHelper.GetBooksByUserAsync(userId);

            var result = books.Select(b => new
            {
                b.Id,
                b.Title,
                b.Author,
                b.PublishedYear,
                CoverImageBase64 = b.CoverImage != null ? Convert.ToBase64String(b.CoverImage) : null
            });

            return Ok(result);
        }
    }
}
