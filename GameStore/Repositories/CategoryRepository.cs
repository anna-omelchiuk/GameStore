using GameStore.Data;
using GameStore.Interfaces;
using GameStore.Models;
using GameStore.Models.Pages;

namespace GameStore.Repositories
{
    public class CategoryRepository : ICategory
    {
        private ApplicationContext _context;

        public CategoryRepository(ApplicationContext context)
        {
            _context = context;
        }

        public PagedList<Category> GetCategories(QueryOptions options)
        {
            return new PagedList<Category>(_context.Categories, options);
        }

        public IEnumerable<Category> GetAllCategories()
        {
            return _context.Categories.OrderBy(e => e.Name).ToList();
        }

        public void AddCategory(Category category)
        {
            category.Description ??= "";
            _context.Categories.Add(category);
            _context.SaveChanges();
        }

        public void UpdateCategory(Category category)
        {
            category.Description ??= "";
            _context.Categories.Update(category);
            _context.SaveChanges();
        }

        public void UpdateAll(Category[] categories)
        {
            Dictionary<int, Category> data = categories.ToDictionary(e => e.Id);
            List<int> ids = data.Keys.ToList();
            List<Category> baseline = _context.Categories.Where(e => ids.Contains(e.Id)).ToList();
            foreach (Category category in baseline)
            {
                Category requestCategory = data[category.Id];
                category.Name = requestCategory.Name;
                category.Description = requestCategory.Description ?? "";
            }
            _context.SaveChanges();
        }

        public void DeleteCategory(Category category)
        {
            _context.Categories.Remove(category);
            _context.SaveChanges();
        }
    }
}
