using EFTask.Data;
using EFTask.Models;

namespace EFTask
{
    internal class Program
    {
  
        static void Main(string[] args)

        {
            ApplicationDbContext _context = new ApplicationDbContext();
            var category1 = new Category()
            {
                Name = "Electronics"
            };
            var category2 = new Category()
            {
                Name = "Electronics"
            };
            var category3 = new Category()
            {
                Name = "Electronics"
            };
            var product1 = new Product()
            {
                Name = "Laptop",
                Price = 1500.00,
                Description = "A high-performance laptop.",
                Rate = 5
            };
            var product2 = new Product()
            {
                Name = "Smartphone",
                Price = 800.00,
                Description = "A latest model smartphone.",
                Rate = 4
            };
            var product3 = new Product()
            {
                Name = "Headphones",
                Price = 200.00,
                Description = "Noise-cancelling headphones.",
                Rate = 4
            };
            _context.categories.AddRange(category1, category2, category3);
            _context.products.AddRange(product1, product2, product3);
            _context.SaveChanges();
        }
   



    }
}