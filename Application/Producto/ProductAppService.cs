using Domain.Entidades;
using Infractructure.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Producto
{
    public class ProductAppService : IProductAppService
    {
        public readonly GeneralRepository<Product> _productRepository;

        public ProductAppService(GeneralRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }
        public void Add(Product category)
        {
            _productRepository.Add(category);
        }

        public void DeleteProduct(int id)
        {
            _productRepository.Delete(_productRepository.GetById(id));
        }

        public List<Product> GetAll()
        {
           return _productRepository.GetAll().ToList();
        }

        public Product GetById(int id)
        {
            return _productRepository.GetById(id);
        }

        public bool UpdateProduct(int id, Product product)
        {
            var existingProduct = _productRepository.GetById(id);
            if (existingProduct == null)
                return false;
            existingProduct.ProductName = product.ProductName;
            existingProduct.SupplierId = product.SupplierId;
            existingProduct.CategoryId = product.CategoryId;
            existingProduct.QuantityPerUnit = product.QuantityPerUnit;
            existingProduct.UnitPrice = product.UnitPrice;
            existingProduct.UnitsInStock = product.UnitsInStock;
            existingProduct.UnitsOnOrder = product.UnitsOnOrder;
            existingProduct.ReorderLevel = product.ReorderLevel; 
            existingProduct.Discontinued = product.Discontinued;
            _productRepository.Save();
            return true;

        }
       
    }
}

