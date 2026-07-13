using Microsoft.AspNetCore.Mvc;
using MyMiniProject.Entities;
using MyMiniProject.Business;

namespace MyMiniProject.WebAPI;

[ApiController]
[Route("api/products")]
public class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public ActionResult<List<Product>> GetAll() => Ok(productService.GetAll());

    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = productService.GetById(id);
        return product is null ? NotFound("Ürün bulunamadı.") : Ok(product);
    }

    [HttpPost]
    public ActionResult<Product> Add(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name) || string.IsNullOrWhiteSpace(product.Category) || product.Price < 0 || product.Stock < 0)
            return BadRequest("Ürün adı ve kategori zorunludur; fiyat ve stok negatif olamaz.");

        var addedProduct = productService.Add(product);
        return CreatedAtAction(nameof(GetById), new { id = addedProduct.Id }, addedProduct);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name) || string.IsNullOrWhiteSpace(product.Category) || product.Price < 0 || product.Stock < 0)
            return BadRequest("Ürün adı ve kategori zorunludur; fiyat ve stok negatif olamaz.");

        return productService.Update(id, product) ? NoContent() : NotFound("Ürün bulunamadı.");
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) =>
        productService.Delete(id) ? NoContent() : NotFound("Ürün bulunamadı.");
}
