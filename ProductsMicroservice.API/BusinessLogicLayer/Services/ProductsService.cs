using AutoMapper;
using BusinessLogicLayer.DTO;
using BusinessLogicLayer.ServiceContracts;
using DataAccessLayer.Context;
using DataAccessLayer.Entities;
using DataAccessLayer.RepositoryContracts;
using FluentValidation;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Services;

public class ProductsService : IProductsService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IValidator<ProductAddRequest> _productAddRequestValidator;
    private readonly IValidator<ProductUpdateRequest> _productUpdateRequestValidator;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductsService> _logger;
    private readonly IProductsRepository _productsRepository;

    public ProductsService(ApplicationDbContext dbContext,
        IValidator<ProductAddRequest> productAddRequestValidator,
        IValidator<ProductUpdateRequest> productUpdateRequestValidator,
        IMapper mapper,
        ILogger<ProductsService> logger,
        IProductsRepository productsRepository)
    {
        _dbContext = dbContext;
        _productAddRequestValidator = productAddRequestValidator;
        _productUpdateRequestValidator = productUpdateRequestValidator;
        _mapper = mapper;
        _logger = logger;
        _productsRepository = productsRepository;
    }

    public async Task<ProductResponse?> AddProduct(ProductAddRequest productAddRequest)
    {
        if (productAddRequest == null)
        {
            throw new ArgumentNullException(nameof(productAddRequest));
        }

        // Use FluentValidation.Results.ValidationResult instead of System.ComponentModel.DataAnnotations.ValidationResult
        FluentValidation.Results.ValidationResult vr = await _productAddRequestValidator.ValidateAsync(productAddRequest);
        if (!vr.IsValid)
        {
            // Optionally, handle validation errors here (e.g., throw exception or return null)
            vr.Errors.Select(e => e.ErrorMessage).ToList()
                .ForEach(errorMessage => _logger.LogError("Validation error: {ErrorMessage}", errorMessage));
        }

        Product product = _mapper.Map<Product>(productAddRequest);
        Product? addedProduct = await _productsRepository.AddProductAsync(product);
        if (addedProduct == null)
        {
            return null;
        }
        ProductResponse? productResponse = _mapper.Map<ProductResponse>(addedProduct);
        return productResponse;
    }

    public async Task<bool?> DeleteProduct(Guid productId)
    {
        Product? existingProduct = await _productsRepository.GetProductByConditionAsync(temp=> temp.ProductID==productId);

        if (existingProduct == null)
        {
            _logger.LogError("Product with ID {ProductId} not found for deletion.", productId);
            return false;
        }

        return await _productsRepository.DeleteProductAsync(productId);
    }

    public async Task<List<ProductResponse?>> GetAllProducts()
    {
      IEnumerable<Product?> products = await _productsRepository.GetAllProductsAsync();
      IEnumerable<ProductResponse?> productResponses = _mapper.Map<IEnumerable<ProductResponse?>>(products);

        return productResponses.ToList();
    }

    public async Task<ProductResponse?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression)
    {
        Product? product = await _productsRepository.GetProductByConditionAsync(conditionExpression);

        if (product == null)
        {
            return null;
        }
        
        ProductResponse? productResponse = _mapper.Map<ProductResponse>(product);
        return productResponse;
    }

    public async Task<List<ProductResponse?>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression)
    {
       IEnumerable<Product?> products= await _productsRepository.GetProductsByConditionAsync(conditionExpression);
        
       IEnumerable<ProductResponse?> productResponse = _mapper.Map<IEnumerable<ProductResponse>>(products);

        return productResponse.ToList();

    }

    public async Task<ProductResponse?> UpdateProduct(ProductUpdateRequest productUpdateRequest)
    {
       Product? product= await _productsRepository.GetProductByConditionAsync(temp => temp.ProductID == productUpdateRequest.ProductId);
        if (product == null)
        {
            _logger.LogError("Product with ID {ProductId} not found for update.", productUpdateRequest.ProductId);
            return null;
        }
        FluentValidation.Results.ValidationResult vr = await _productUpdateRequestValidator.ValidateAsync(productUpdateRequest);
        if (!vr.IsValid)
        {
            // Optionally, handle validation errors here (e.g., throw exception or return null)
            vr.Errors.Select(e => e.ErrorMessage).ToList()
                .ForEach(errorMessage => _logger.LogError("Validation error: {ErrorMessage}", errorMessage));
        }
        // Map the updated fields from the request to the existing product entity
        _mapper.Map(productUpdateRequest, product);
        Product? updatedProduct = await _productsRepository.UpdateProductAsync(product);
        if (updatedProduct == null)
        {
            return null;
        }
        ProductResponse? productResponse = _mapper.Map<ProductResponse>(updatedProduct);
        return productResponse;
    }
}
