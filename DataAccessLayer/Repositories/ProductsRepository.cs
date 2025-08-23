using DataAccessLayer.Context;
using DataAccessLayer.Entities;
using DataAccessLayer.RepositoryContracts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories;

public class ProductsRepository : IProductsRepository
{
    private readonly ApplicationDbContext _dbcontext;
    public ProductsRepository(ApplicationDbContext dbContext)
    {
           _dbcontext = dbContext;
    }
    public async Task<Product?> AddProductAsync(Product product)
    {
        await _dbcontext.Products.AddAsync(product);
        _dbcontext.SaveChanges();
        return product;
    }

    public async Task<bool?> DeleteProductAsync(Guid productId)
    {
       
        Product? existingProduct= await _dbcontext.Products.FirstOrDefaultAsync(p => p.ProductID == productId);
        if (existingProduct == null)
        {
            return false;
        }
        else {

            _dbcontext.Products.Remove(existingProduct);
            int affectedRowsCount= await _dbcontext.SaveChangesAsync();
            return affectedRowsCount > 0;
        }
    }

    public async Task<IEnumerable<Product?>> GetAllProductsAsync()
    {
        return await _dbcontext.Products.ToListAsync();

    }

    public async Task<Product?> GetProductByConditionAsync(Expression<Func<Product, bool>> conditionExpression)
    {
       return await _dbcontext.Products.FirstOrDefaultAsync(conditionExpression);
    }

    public async Task<IEnumerable<Product?>> GetProductsByConditionAsync(Expression<Func<Product, bool>> conditionExpression)
    {
        return await _dbcontext.Products.Where(conditionExpression).ToListAsync();
    }

    public async Task<Product?> UpdateProductAsync(Product product)
    {
        Product? existingProduct = await _dbcontext.Products.FirstOrDefaultAsync(p => p.ProductID == product.ProductID);
        if (existingProduct == null)
        {
            return null;
        }
        else
        {
            existingProduct.ProductName = product.ProductName;
            existingProduct.UnitPrice = product.UnitPrice;
            existingProduct.QuantityInStock = product.QuantityInStock;    
            _dbcontext.Products.Update(existingProduct);
            await _dbcontext.SaveChangesAsync();
            return existingProduct;
        }
    }
}
