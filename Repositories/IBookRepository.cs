using QLSach.Models;

namespace QLSach.Repositories
{
    public interface IBookRepository
    {
        List<Book> GetAll();
        void Add(Book book, List<int> authorIds, List<int> categoryIds);
        void Update(Book updateBook, List<int> authorIds, List<int> categoryIds);
        void Delete(int id);
    }
}