using Domain.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Application.Producto.Dto
{
    public class ProductDto
    {
        public string ProductName { get; set; } = null!;
       // public int? SupplierId { get; set; }
        public int? CategoryId { get; set; }                    
        public string? QuantityPerUnit { get; set; }       
        public decimal? UnitPrice { get; set; }
        public short? UnitsInStock { get; set; }
        public short? UnitsOnOrder { get; set; }
        public short? ReorderLevel { get; set; }
        public bool Discontinued { get; set; }
    }
}
