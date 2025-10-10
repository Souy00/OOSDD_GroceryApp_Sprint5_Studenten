using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Models;

namespace Grocery.Core.Data.Repositories
{
    public class ProductCategoryRepository : IProductCategoryRepository
    {
        private readonly List<ProductCategory> productCategories;

        public ProductCategoryRepository()
        {
            productCategories = new List<ProductCategory>
            {
                new ProductCategory(1, 3, 1), // Melk → Zuivel
                new ProductCategory(2, 3, 2), // Kaas → Zuivel
                new ProductCategory(3, 2, 3), // Brood → Bakkerij
                new ProductCategory(4, 5, 4), // Cornflakes → Ontbijt
            };
        }

        public ProductCategory Add(ProductCategory item)
        {
            productCategories.Add(item);
            return item;
        }

        public List<ProductCategory> GetAll()
        {
            return productCategories;
        }
    }
}
