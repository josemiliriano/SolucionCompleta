using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entidades;


namespace Infractructure.Data
{
    public class MyDataContext:DbContext
    {
        public MyDataContext(DbContextOptions<MyDataContext> options) : base(options)
        {
        }   
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

    }
    
}
