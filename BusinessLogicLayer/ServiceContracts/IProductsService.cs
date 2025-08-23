using BusinessLogicLayer.DTO;
using DataAccessLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.ServiceContracts;

public interface IProductsService
{
    public Task<List<ProductResponse?>> GetAllProducts();
    public Task<List<ProductResponse?>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression);
    public Task<ProductResponse?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression);

    public Task<ProductResponse?> AddProduct(ProductAddRequest productAddRequest);
    public Task<ProductResponse?> UpdateProduct(ProductUpdateRequest productUpdateRequest);
    public Task<bool?> DeleteProduct(Guid productId);

}
