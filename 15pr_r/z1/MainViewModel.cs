using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;

namespace z1
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly WarehouseService _warehouseService;
        private ObservableCollection<ProductModel> _allProducts;
        private ObservableCollection<ProductModel> _filteredProducts;
        private ProductModel _selectedProduct;
        private string _selectedCategory;
        private bool _isLoading;
        private int _nextId = 6;

        public ObservableCollection<string> Categories { get; set; }

        public ObservableCollection<ProductModel> FilteredProducts
        {
            get => _filteredProducts;
            set { _filteredProducts = value; OnPropertyChanged(); }
        }

        public ProductModel SelectedProduct
        {
            get => _selectedProduct;
            set { _selectedProduct = value; OnPropertyChanged(); }
        }

        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged();
                ApplyFilter();
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set { _isLoading = value; OnPropertyChanged(); }
        }

        public ICommand LoadProductsCommand { get; }
        public ICommand AddProductCommand { get; }
        public ICommand EditProductCommand { get; }
        public ICommand DeleteProductCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public MainViewModel()
        {
            _warehouseService = new WarehouseService();

            Categories = new ObservableCollection<string>
            {
                "Электроника",
                "Комплектующие",
                "Периферия",
                "Бытовая техника"
            };

            _allProducts = new ObservableCollection<ProductModel>();
            FilteredProducts = new ObservableCollection<ProductModel>();

            LoadProductsCommand = new RelayCommand(async _ => await LoadProductsAsync(), _ => !IsLoading);
            AddProductCommand = new RelayCommand(_ => AddProduct());
            EditProductCommand = new RelayCommand(_ => EditProduct(), _ => SelectedProduct != null);
            DeleteProductCommand = new RelayCommand(_ => DeleteProduct(), _ => SelectedProduct != null);
        }

        private async Task LoadProductsAsync()
        {
            IsLoading = true;
            try
            {
                _allProducts = await _warehouseService.LoadProductsAsync();
                _nextId = _allProducts.Count + 1;
                ApplyFilter();
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void AddProduct()
        {
            var newProduct = new ProductModel
            {
                Id = _nextId++,
                Name = "Новый товар",
                Quantity = 0,
                Price = 0,
                Category = Categories.FirstOrDefault()
            };
            _allProducts.Add(newProduct);
            ApplyFilter();
            SelectedProduct = newProduct;
        }

        private void EditProduct()
        {
            if (SelectedProduct == null) return;
            System.Windows.MessageBox.Show($"Товар \"{SelectedProduct.Name}\" обновлён", "Редактирование");
        }

        private void DeleteProduct()
        {
            if (SelectedProduct == null) return;

            var result = System.Windows.MessageBox.Show($"Удалить товар \"{SelectedProduct.Name}\"?", "Подтверждение",
                System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Question);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                _allProducts.Remove(SelectedProduct);
                ApplyFilter();
            }
        }

        private void ApplyFilter()
        {
            var filtered = string.IsNullOrEmpty(SelectedCategory)
                ? _allProducts
                : new ObservableCollection<ProductModel>(_allProducts.Where(p => p.Category == SelectedCategory));

            FilteredProducts.Clear();
            foreach (var product in filtered)
            {
                FilteredProducts.Add(product);
            }
        }
    }
}