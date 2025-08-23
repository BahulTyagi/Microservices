using DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.RepositoryContracts;

public interface IProductsRepository
{
    /// <summary>
    /// Retrieves all products from the repository.
    /// </summary>
    /// <returns>All Products</returns>
    Task<IEnumerable<Product?>> GetAllProductsAsync();
    Task<IEnumerable<Product?>> GetProductsByConditionAsync(Expression<Func<Product, bool>> conditionExpression);

    Task<Product?> GetProductByConditionAsync(Expression<Func<Product, bool>> conditionExpression);

    Task<Product?> AddProductAsync(Product product);
    Task<Product?> UpdateProductAsync(Product product);
    Task<bool?> DeleteProductAsync(Guid productId);
}
