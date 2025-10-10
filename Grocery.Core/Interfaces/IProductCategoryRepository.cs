using Grocery.Core.Models;

namespace Grocery.Core.Interfaces.Repositories
{
    public interface IProductCategoryRepository
    {
        ProductCategory Add(ProductCategory item);
        List<ProductCategory> GetAll();
    }
}
