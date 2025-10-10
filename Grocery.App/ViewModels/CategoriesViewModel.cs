using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Grocery.Core.Models;
using Grocery.Core.Interfaces.Services;
using System.Collections.ObjectModel;

namespace Grocery.App.ViewModels
{
    public partial class CategoriesViewModel : ObservableObject
    {
        private readonly ICategoryService _categoryService;

        public ObservableCollection<Category> Categories { get; set; }

        // Constructor via DI
        public CategoriesViewModel(ICategoryService categoryService)
        {
            _categoryService = categoryService;
            Categories = new ObservableCollection<Category>(_categoryService.GetAll());
        }

        [RelayCommand]
        public async Task SelectCategory(Category category)
        {
            var parameters = new Dictionary<string, object>
            {
                { nameof(Category), category }
            };
            // Navigeer naar ProductCategoriesView via Shell
            await Shell.Current.GoToAsync(nameof(ProductCategoriesView), true, parameters);
        }
    }
}
