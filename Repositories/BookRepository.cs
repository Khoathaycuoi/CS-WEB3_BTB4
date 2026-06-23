using Microsoft.EntityFrameworkCore;
using QLSach.Models;

namespace QLSach.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly QlsachContext _context;

        public BookRepository(QlsachContext context)
        {
            _context = context;
        }

        public List<Book> GetAll()
        {
            return _context.Books
                .Include(b => b.BookAuthors)
                .Include(b => b.BookCategories)
                .ToList();
        }

        public Book GetById(int id)
        {
            return _context.Books
                .Include(b => b.BookAuthors)
                .Include(b => b.BookCategories)
                .FirstOrDefault(b => b.Id == id);
        }

        public void Add(Book book, List<int> authorIds, List<int> categoryIds) { 
            var authors  = _context.Authors.Where(a => authorIds.Contains(a.Id)).ToList();
            var categories = _context.Categories.Where(c => categoryIds.Contains(c.Id)).ToList();

            book.BookAuthors = new List<BookAuthor>();
            book.BookCategories = new List<BookCategory>();

            foreach (var authorId in authorIds)
            {
                book.BookAuthors.Add(new BookAuthor { AuthorId = authorId });
            }

            foreach (var categoryId in categoryIds)
            {
                book.BookCategories.Add(new BookCategory { CategoryId = categoryId });
            }

            _context.Books.Add(book);
            _context.SaveChanges();
        }

        public void Update(Book updateBook, List<int> authorIds, List<int> categoryIds)
        {
            var book = _context.Books
                .Include(b => b.BookAuthors)
                .Include(b => b.BookCategories)
                .FirstOrDefault(b => b.Id == updateBook.Id);
            if(book == null)
            {
                return;
            }

            book.Name = updateBook.Name;
            book.Price = updateBook.Price;
            book.PublishedYear = updateBook.PublishedYear;
            book.Language = updateBook.Language;
            book.ImageUrl = updateBook.ImageUrl;
            book.UpdatedAt = DateTime.Now;

            book.BookCategories.Clear();
            book.BookAuthors.Clear();

            var authors = _context.Authors.Where(a => authorIds.Contains(a.Id)).ToList();
            foreach (var authorId in authorIds)
            {
                book.BookAuthors.Add(new BookAuthor { AuthorId = authorId });
            }

            foreach (var categoryId in categoryIds)
            {
                book.BookCategories.Add(new BookCategory { CategoryId = categoryId });
            }

            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var book = _context.Books
                .Include(b => b.BookAuthors)
                .Include(b => b.BookCategories)
                .FirstOrDefault(b => b.Id == id);
            if( book == null ) { return; }
            book.BookAuthors.Clear();
            book.BookCategories.Clear();
            _context.Books.Remove(book);
            _context.SaveChanges();
        }

    }
}