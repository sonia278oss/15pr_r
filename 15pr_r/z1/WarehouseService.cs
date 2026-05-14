using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace z1
{
    public class WarehouseService
    {
        public async Task<ObservableCollection<ProductModel>> LoadProductsAsync()
        {
            await Task.Delay(2000);
            var products = new ObservableCollection<ProductModel>
            {
                new ProductModel { Id = 1, Name = "Ноутбук Lenovo", Quantity = 10, Price = 45000, Category = "Электроника" },
                new ProductModel { Id = 2, Name = "Мышь Logitech", Quantity = 50, Price = 1200, Category = "Периферия" },
                new ProductModel { Id = 3, Name = "Клавиатура Defender", Quantity = 30, Price = 2500, Category = "Периферия" },
                new ProductModel { Id = 4, Name = "Монитор Samsung", Quantity = 8, Price = 18900, Category = "Электроника" },
                new ProductModel { Id = 5, Name = "Процессор Intel", Quantity = 15, Price = 22500, Category = "Комплектующие" }
            };
            return products;
        }
        public async Task SaveProductsAsync(ObservableCollection<ProductModel> products)
        {
            await Task.Delay(500);
        }
    }
}