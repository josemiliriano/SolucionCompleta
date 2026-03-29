using Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Categoria
{
    public interface ICategoryAppService
    {
        void Add(Category category);
        List<Category> GetAll();
        Category GetById(int id);
        bool UpdateCategory(int id, Category category);
        void DeleteCategory(int id);
    }
}
