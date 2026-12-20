using Microsoft.EntityFrameworkCore;
using ModelBindingPr.Models;
using ModelBindingPr.Repository;

namespace ModelBindingPr.Services;

public class ProductService
{
    private readonly AppDbContext _context;
    public ProductService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<Product>> GetProducts()
    {
        return await _context.Products.ToListAsync();
    }

    public async Task<Product?> GetProduct(int id)
    {
        return await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Product> CreateProduct(Product product)
    {
         await _context.Products.AddAsync(product);
         await _context.SaveChangesAsync();
         return product;
    }

    public async Task<Product?> UpdateProduct(Product product)
    {
        var foundedProduct = await GetProduct(product.Id);
        if (foundedProduct == null)
        {
            return null;
        }
        foundedProduct.Name = product.Name;
        foundedProduct.Price = product.Price;
        await _context.SaveChangesAsync();
        return foundedProduct;
    }

    public async Task<Product?> DeleteProduct(int id)
    {
        var foundProduct = await GetProduct(id);
        if (foundProduct == null)
        {
            return null;
        }
        _context.Products.Remove(foundProduct);
        await _context.SaveChangesAsync();
        return foundProduct;
    }
    
    public async Task<Product[]> FindByName(string name)
    {
        var products = await _context.Products.Where(p => p.Name.Contains(name)).ToListAsync();
        
        return products.ToArray();
    }
}