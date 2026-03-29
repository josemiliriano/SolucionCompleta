using Application.Producto;
using Application.Producto.Dto;
using Domain.Entidades;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiCompleta.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductAppService _productAppService;

        public ProductController(IProductAppService productAppService)
        {
            _productAppService = productAppService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var products = _productAppService.GetAll();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _productAppService.GetById(id);
            if (product == null)
                return NotFound();
            return Ok(product);
        }

        
        [HttpPost]
        public IActionResult AddProduct(ProductDto dto)
        {
            var product = new Product
            {
                ProductName = dto.ProductName,
               // SupplierId = dto.SupplierId,
                CategoryId = dto.CategoryId,
                QuantityPerUnit = dto.QuantityPerUnit,
                UnitPrice = dto.UnitPrice,
                UnitsInStock = dto.UnitsInStock,
                UnitsOnOrder = dto.UnitsOnOrder,
                ReorderLevel = dto.ReorderLevel,
                Discontinued = dto.Discontinued
            };

            _productAppService.Add(product);

            return CreatedAtAction(nameof(GetById), new { id = product.ProductId }, product);
        }

        [HttpPut]
        public IActionResult Update(int id, ProductDto dto)
        {
            var product = new Product
            {
                ProductName = dto.ProductName,
               // SupplierId = dto.SupplierId,
                CategoryId = dto.CategoryId,
                QuantityPerUnit = dto.QuantityPerUnit,
                UnitPrice = dto.UnitPrice,
                UnitsInStock = dto.UnitsInStock,
                UnitsOnOrder = dto.UnitsOnOrder,
                ReorderLevel = dto.ReorderLevel,
                Discontinued = dto.Discontinued
            };
            var result = _productAppService.UpdateProduct(id, product);
            if (!result)
                return NotFound();
            var updatedProduct = _productAppService.GetById(id);
            return Ok(updatedProduct);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = _productAppService.GetById(id);
            if (product == null)            
                return NotFound();
                _productAppService.DeleteProduct(id);
                return Ok(product);            
        }
    }
}
