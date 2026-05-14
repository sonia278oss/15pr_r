using System.Collections.ObjectModel;
namespace z1
{
    public class WarehouseModel
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public ObservableCollection<ProductModel> Products { get; set; }
        public WarehouseModel()
        {
            Products = new ObservableCollection<ProductModel>();
        }
    }
}