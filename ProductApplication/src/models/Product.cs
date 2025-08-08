
using System.Collections.Generic;
using System.Linq;



namespace ProductApplication.src.models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty; // Fixed spelling
        public double Price { get; set; }
    }
}

