using Domain.Entidades;
using Infractructure.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Categoria
{
    public class CategoryAppService : ICategoryAppService
    {
        private readonly GeneralRepository<Category> _categoryRepository;
        public CategoryAppService(GeneralRepository<Category> categoryRepository) 
        { 
            _categoryRepository = categoryRepository;
        }
        public void Add(Category category)
        {
            _categoryRepository.Add(category);
        }

        public void DeleteCategory(int id)
        {
            _categoryRepository.Delete(_categoryRepository.GetById(id));
        }       

        public List<Category> GetAll()
        {
            return _categoryRepository.GetAll().ToList();
        }

        public Category GetById(int id)
        {
         return _categoryRepository.GetById(id);
        }
        
        public bool UpdateCategory(int id, Category category)
        {
            var existingCategory = _categoryRepository.GetById(id);

            if (existingCategory == null)
                return false;

            existingCategory.CategoryName = category.CategoryName;
            existingCategory.Description = category.Description;

            _categoryRepository.Save();

            return true;
        }

        
    }
}
