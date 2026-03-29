using Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Producto
{
    public interface IProductAppService
    {
        void Add(Product category);
        List<Product> GetAll();
        Product GetById(int id);
        bool UpdateProduct(int id, Product product);
        void DeleteProduct(int id);
    }
}
