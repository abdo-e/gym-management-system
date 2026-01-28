using System.Collections.Generic;
using GymManagement.Models;

namespace GymManagement.Services
{
    public interface IInventoryService
    {
        // Product Management
        IEnumerable<Product> GetAllProducts();
        IEnumerable<Product> SearchProducts(string searchText, string? category = null);
        Product? GetProductById(int id);
        void AddProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(int id);
        void UpdateStock(int productId, int quantityChange);

        // Sales Management
        void ProcessSale(Sale sale);
        IEnumerable<Sale> GetSalesHistory();
        IEnumerable<Sale> GetSalesByDateRange(System.DateTime start, System.DateTime end);
        decimal GetTotalRevenue(System.DateTime start, System.DateTime end);
    }
}
