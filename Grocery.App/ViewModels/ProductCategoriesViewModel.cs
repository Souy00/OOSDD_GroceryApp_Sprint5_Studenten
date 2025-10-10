using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using System.Collections.ObjectModel;

namespace Grocery.App.ViewModels
{
    public partial class ProductCategoriesViewModel : ObservableObject
    {
        private readonly IProductCategoryService _productCategoryService;
        private readonly IProductService _productService;

        public ObservableCollection<Product> AvailableProducts { get; set; } = new();
        public ObservableCollection<ProductCategory> ProductCategories { get; set; } = new();

        [ObservableProperty]
        private Category category;

        public ProductCategoriesViewModel(IProductCategoryService productCategoryService, IProductService productService)
        {
            _productCategoryService = productCategoryService;
            _productService = productService;
        }

        partial void OnCategoryChanged(Category oldValue, Category newValue)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            var pcList = _productCategoryService.GetAllOnCategoryId(Category.Id);
            ProductCategories = new ObservableCollection<ProductCategory>(pcList);
            AvailableProducts = new ObservableCollection<Product>(pcList.Select(pc => pc.Product));
        }

        [RelayCommand]
        public void AddProduct(Product product)
        {
            // logica toevoegen
        }
    }
}
