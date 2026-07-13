using MyMiniProject.Entities;

namespace MyMiniProject.DataAccess;

public interface IProductRepository
{
    List<Product> GetAll();
    Product? GetById(int id);
    Product Add(Product product);
    bool Update(Product product);
    bool Delete(Product product);
}
