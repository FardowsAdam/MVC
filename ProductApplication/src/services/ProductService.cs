using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProductApplication.src.models;



namespace ProductApplication.src.services
{
    public class ProductService
    {
        private List<Product> _products = new List<Product>();
        public ProductService()
        {

            _products.Add(new Product { Id = 1, Name = "P1", Description = "Description1", Price = 12.1 });
            _products.Add(new Product { Id = 2, Name = "P2", Description = "Description2", Price = 12.2 });
            _products.Add(new Product { Id = 3, Name = "P3", Description = "Description3", Price = 12.3 });



        }






        public List<Product> GetProducts()
        {
            return _products;
        }

        public Product? GetProductById(int id)
    {
        return _products.FirstOrDefault(p => p.Id == id) ;
    }

     public List<Product> GetProductsOrderedByPrice()
        {
            return _products.OrderBy(p => p.Price).ToList();
        }

   
    }
}


