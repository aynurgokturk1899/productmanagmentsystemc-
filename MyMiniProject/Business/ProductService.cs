using MyMiniProject.DataAccess;
using MyMiniProject.Entities;

namespace MyMiniProject.Business;

public class ProductService(IProductRepository productRepository) : IProductService
{
    public List<Product> GetAll() => productRepository.GetAll();

    public Product? GetById(int id) => productRepository.GetById(id);

    public Product Add(Product product)
    {
        return productRepository.Add(product);
    }

    public bool Update(int id, Product product)
    {
        var existingProduct = GetById(id);
        if (existingProduct is null) return false;

        existingProduct.Name = product.Name;
        existingProduct.Price = product.Price;
        existingProduct.Category = product.Category;
        existingProduct.Stock = product.Stock;
        return productRepository.Update(existingProduct);
    }

    public bool Delete(int id)
    {
        var product = GetById(id);
        return product is not null && productRepository.Delete(product);
    }
}
