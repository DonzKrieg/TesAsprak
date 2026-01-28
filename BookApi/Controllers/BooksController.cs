using System.Text.Json;
using BookApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly string _filePath = Path.Combine(Directory.GetCurrentDirectory(), "books.json");

        private List<Book> LoadBooks()
        {
            if (!System.IO.File.Exists(_filePath))
            {
                return new List<Book>();
            }
            var jsonData = System.IO.File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Book>>(jsonData) ?? new List<Book>();
        }

        private void SaveBooks(List<Book> books)
        {
            var jsonData = JsonSerializer.Serialize(books, new JsonSerializerOptions { WriteIndented = true });
            System.IO.File.WriteAllText(_filePath, jsonData);
        }

        [HttpGet]
        public ActionResult<List<Book>> GetBooks()
        {
            var books = LoadBooks();
            return Ok(books);
        }

        [HttpGet("{id}")]
        public ActionResult<Book> GetBook(int id)
        {
            var books = LoadBooks();
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [HttpPost]
        public ActionResult<Book> CreateBook([FromBody] Book newBook)
        {
            if (string.IsNullOrEmpty(newBook.Judul) || string.IsNullOrEmpty(newBook.Penulis) || newBook.TahunTerbit <= 0)
            {
                return BadRequest("Invalid book data.");
            }

            var books = LoadBooks();
            newBook.Id = books.Any() ? books.Max(b => b.Id) + 1 : 1;
            books.Add(newBook);
            SaveBooks(books);
            return CreatedAtAction(nameof(GetBook), new { id = newBook.Id }, newBook);
        }

        [HttpPut("{id}")]
        public ActionResult<Book> UpdateBook(int id, [FromBody] Book updatedBook)
        {
            var books = LoadBooks();
            var index = books.FindIndex(b => b.Id == id);
            if (index == -1)
            {
                return NotFound();
            }

            books[index].Judul = updatedBook.Judul;
            books[index].Penulis = updatedBook.Penulis;
            books[index].TahunTerbit = updatedBook.TahunTerbit;
            books[index].Tersedia = updatedBook.Tersedia;

            SaveBooks(books);
            return Ok(books[index]);
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteBook(int id)
        {
            var books = LoadBooks();
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return NotFound();
            }
            books.Remove(book);
            SaveBooks(books);
            return NoContent();
        }
    }
}
