using Microsoft.EntityFrameworkCore;
using QLSach.Models;

namespace QLSach.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly QlsachContext _context;

        public CategoryRepository(QlsachContext context)
        {
            _context = context;
        }

        public List<Category> GetAll() => _context.Categories.Include(c => c.BookCategories).ToList();


        public void Add(Category category, List<int> BookIds)
        {
            var books = _context.Books.Where(b => BookIds.Contains(b.Id)).ToList();
            category.BookCategories = new List<BookCategory>();
            _context.Categories.Add(category);
            _context.SaveChanges();
        }

        public void Update(Category updateCategory, List<int> bookIds)
        {
            var category = _context.Categories
                .Include(c => c.BookCategories)
                .FirstOrDefault(c => c.Id == updateCategory.Id);
            if (category == null)
            {
                return;
            }
            category.Name = updateCategory.Name;
            category.Description = updateCategory.Description;
            category.BookCategories.Clear();

            var books = _context.Books.Where(b => bookIds.Contains(b.Id)).ToList();
            foreach(var book in books)
            {
                category.BookCategories.Add(new BookCategory { BookId = book.Id, CategoryId = category.Id });
            }
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var category = _context.Categories
                .Include(c => c.BookCategories)
                .FirstOrDefault(c => c.Id == id);
            category.BookCategories.Clear();
            _context.Categories.Remove(category);
            _context.SaveChanges();
        }
    }
}