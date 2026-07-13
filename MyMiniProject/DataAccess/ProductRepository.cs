using MyMiniProject.Entities;

namespace MyMiniProject.DataAccess;

public class ProductRepository(AppDbContext context) : IProductRepository
{
    public List<Product> GetAll() => context.Products.OrderBy(product => product.Id).ToList();

    public Product? GetById(int id) => context.Products.Find(id);

    public Product Add(Product product)
    {
        context.Products.Add(product);
        context.SaveChanges();
        return product;
    }

    public bool Update(Product product)
    {
        context.Products.Update(product);
        return context.SaveChanges() > 0;
    }

    public bool Delete(Product product)
    {
        context.Products.Remove(product);
        return context.SaveChanges() > 0;
    }
}
