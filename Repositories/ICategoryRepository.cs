using QLSach.Models;

namespace QLSach.Repositories
{
    public interface ICategoryRepository
    {
        List<Category> GetAll();
        void Add(Category category, List<int> BookIds);
        void Update(Category updateCategory, List<int> bookIds);
        void Delete(int id);
    }
}
