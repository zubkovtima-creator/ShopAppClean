using Microsoft.EntityFrameworkCore;
using ShopAppClean.Data;
using ShopAppClean.Models;

namespace ShopAppClean.Services
{
    public class ServiceProduct : IServiceProduct
    {
        private readonly ProductContext _context;

        public ServiceProduct(ProductContext context)
        {
            _context = context;
        }

        public async Task<Product?> CreateAsync(Product product)
        {
            if (product == null) return null;
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<IEnumerable<Product>> ReadAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products.FindAsync(id);
        }

        public async Task<Product?> UpdateAsync(int id, Product product)
        {
            if (product == null || id != product.Id) return null;
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}