using Microsoft.AspNetCore.Mvc;
using ProductCatalog.API.Data;
using ProductCatalog.API.Models;

namespace ProductCatalog.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;
    public ProductsController(AppDbContext context)
    {
        _context =  context;
    }

    [HttpGet]
    public ActionResult<List<ProductModel>> SearchProducts()
    {
        var product = _context.Product.ToList();
        return Ok(product);
    }
    
    [HttpGet]
    [Route("{id}")]
    public ActionResult<ProductModel> SearchProductsId(int id)
    {
        var product = _context.Product.Find(id);
        if (product == null)
        {
            return NotFound("Registro não localizado!");
        }

        return Ok(product);
    }
    
    [HttpPost]
    public ActionResult<ProductModel> CreateProduct(ProductModel productModel)
    {
        if (productModel == null)
        {
            return BadRequest("Ocorreu um erro na solicitação!");
        }

        _context.Product.Add(productModel);
        _context.SaveChanges();
        return CreatedAtAction(nameof(SearchProductsId), new { id = productModel.Id }, productModel);
    }
    
    [HttpPut]
    [Route("{id}")]
        public ActionResult<ProductModel> CreateProduct(ProductModel productModel, int id)
        {
            var product = _context.Product.Find(id);
            if (product == null)
            {
                return NotFound("Registro não localizado!");
            }

            product.Name = productModel.Name;
            product.Description = productModel.Description;
            product.QuantityStock = productModel.QuantityStock;
            product.BarCode = productModel.BarCode;
            product.Brand = productModel.Brand;

            _context.Product.Update(product);
            _context.SaveChanges();
            
            return NoContent();
        }
        
    [HttpDelete("{id}")]
    public ActionResult<ProductModel> DeleteProduct(int id)
    {
        var product = _context.Product.Find(id);
        if (product == null)
        {
            return NotFound("Registro não localizado!");
        }
        _context.Product.Remove(product);
        _context.SaveChanges();
        return NoContent();
        
    }

}