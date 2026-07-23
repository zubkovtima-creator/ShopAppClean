using ShopAppClean.Models;

namespace ShopAppClean.Services
{
    public interface IServiceProduct
    {
        Task<Product?> CreateAsync(Product product);
        Task<IEnumerable<Product>> ReadAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<Product?> UpdateAsync(int id, Product product);
        Task<bool> DeleteAsync(int id);
    }
}