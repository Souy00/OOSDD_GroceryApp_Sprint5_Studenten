using Grocery.Core.Models;
using System.Collections.Generic;

namespace Grocery.Core.Interfaces.Services
{
    public interface IProductCategoryService
    {
        ProductCategory Add(ProductCategory item);
        List<ProductCategory> GetAll();
        List<ProductCategory> GetAllOnCategoryId(int id);
    }
}
