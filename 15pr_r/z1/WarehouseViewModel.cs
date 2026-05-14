using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;

namespace z1
{
    public class WarehouseViewModel : INotifyPropertyChanged
    {
        private readonly WarehouseService _service;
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
            set
            {
                _isLoading = value;
                OnPropertyChanged();
                // Обновляем состояние команд при изменении IsLoading
                (LoadProductsCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        // Команды
        public ICommand LoadProductsCommand { get; }
        public ICommand AddProductCommand { get; }
        public ICommand EditProductCommand { get; }
        public ICommand DeleteProductCommand { get; }
        public ICommand ResetFilterCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public WarehouseViewModel()
        {
            _service = new WarehouseService();

            Categories = new ObservableCollection<string>
            {
                "Электроника",
                "Комплектующие",
                "Периферия",
                "Бытовая техника"
            };

            _allProducts = new ObservableCollection<ProductModel>();
            FilteredProducts = new ObservableCollection<ProductModel>();

            // Инициализация команд
            LoadProductsCommand = new RelayCommand(async _ => await LoadProductsAsync(), _ => !IsLoading);
            AddProductCommand = new RelayCommand(_ => AddProduct());
            EditProductCommand = new RelayCommand(_ => EditProduct(), _ => SelectedProduct != null);
            DeleteProductCommand = new RelayCommand(_ => DeleteProduct(), _ => SelectedProduct != null);
            ResetFilterCommand = new RelayCommand(_ => ResetFilter());
        }

        // Асинхронная загрузка товаров
        private async Task LoadProductsAsync()
        {
            IsLoading = true;

            try
            {
                _allProducts = await _service.LoadProductsAsync();
                _nextId = _allProducts.Count + 1;
                ApplyFilter();

                if (_allProducts.Count > 0)
                    SelectedProduct = _allProducts.FirstOrDefault();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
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
            System.Windows.MessageBox.Show($"Товар \"{SelectedProduct.Name}\" обновлён", "Редактирование",
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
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
            FilteredProducts.Clear();

            var filtered = string.IsNullOrEmpty(SelectedCategory)
                ? _allProducts
                : new ObservableCollection<ProductModel>(_allProducts.Where(p => p.Category == SelectedCategory));

            foreach (var product in filtered)
            {
                FilteredProducts.Add(product);
            }
        }

        private void ResetFilter()
        {
            SelectedCategory = null;
            ApplyFilter();
        }
    }
}