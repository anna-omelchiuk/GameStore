using GameStore.Data;
using GameStore.Interfaces;
using GameStore.Models;
using GameStore.Models.Pages;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Repositories
{
    public class ProductRepository : IProduct
    {
        private ApplicationContext _context;

        public ProductRepository(ApplicationContext context)
        {
            _context = context;
        }

        public PagedList<Product> GetProducts(QueryOptions options, int category = 0)
        {
            IQueryable<Product> products = _context.Products.Include(e => e.Category);
            if (category != 0)
            {
                products = products.Where(e => e.CategoryId == category);
            }
            return new PagedList<Product>(products, options);
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _context.Products.Include(e => e.Category);
        }

        public IEnumerable<Product> GetNewProducts(int count)
        {
            return _context.Products.Include(e => e.Category)
                .OrderByDescending(e => e.Id)
                .Take(count)
                .ToList();
        }

        public Product GetProduct(int id)
        {
            return _context.Products.Include(e => e.Category).FirstOrDefault(e => e.Id == id);
        }

        public void AddProduct(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void UpdateProduct(Product product)
        {
            Product product2 = _context.Products.Find(product.Id);
            product2.Name = product.Name;
            product2.Description = product.Description;
            product2.RetailPrice = product.RetailPrice;
            product2.PurchasePrice = product.PurchasePrice;
            product2.CategoryId = product.CategoryId;
            _context.SaveChanges();
        }

        public void UpdateAll(Product[] products)
        {
            Dictionary<int, Product> data = products.ToDictionary(e => e.Id);
            List<int> ids = data.Keys.ToList();
            List<Product> baseline = _context.Products.Where(e => ids.Contains(e.Id)).ToList();
            foreach (Product product in baseline)
            {
                Product requestProduct = data[product.Id];
                product.Name = requestProduct.Name;
                product.CategoryId = requestProduct.CategoryId;
                product.RetailPrice = requestProduct.RetailPrice;
                product.PurchasePrice = requestProduct.PurchasePrice;
            }
            _context.SaveChanges();
        }

        public void DeleteProduct(Product product)
        {
            _context.Products.Remove(product);
            _context.SaveChanges();
        }
    }
}
