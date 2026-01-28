using System;
using System.Collections.Generic;
using System.Linq;
using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly GymDbContext _context;

        public InventoryService(GymDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _context.Products
                .OrderBy(p => p.Name)
                .ToList();
        }

        public IEnumerable<Product> SearchProducts(string searchText, string? category = null)
        {
            var query = _context.Products.Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(searchText) || 
                                       (p.Description != null && p.Description.ToLower().Contains(searchText)));
            }

            if (!string.IsNullOrWhiteSpace(category) && category != "All")
            {
                query = query.Where(p => p.Category == category);
            }

            return query.OrderBy(p => p.Name).ToList();
        }

        public Product? GetProductById(int id)
        {
            return _context.Products.Find(id);
        }

        public void AddProduct(Product product)
        {
            product.CreatedAt = DateTime.Now;
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void UpdateProduct(Product product)
        {
            var existing = _context.Products.Find(product.Id);
            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(product);
                _context.SaveChanges();
            }
        }

        public void DeleteProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                product.IsActive = false; // Soft delete
                _context.SaveChanges();
            }
        }

        public void UpdateStock(int productId, int quantityChange)
        {
            var product = _context.Products.Find(productId);
            if (product != null)
            {
                product.StockQuantity += quantityChange;
                if (product.StockQuantity < 0) product.StockQuantity = 0;
                _context.SaveChanges();
            }
        }

        public void ProcessSale(Sale sale)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                sale.SaleDate = DateTime.Now;
                _context.Sales.Add(sale);

                foreach (var item in sale.SaleItems)
                {
                    var product = _context.Products.Find(item.ProductId);
                    if (product != null)
                    {
                        if (product.StockQuantity < item.Quantity)
                        {
                            throw new InvalidOperationException($"Insufficient stock for product: {product.Name}");
                        }
                        product.StockQuantity -= item.Quantity;
                    }
                }

                _context.SaveChanges();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public IEnumerable<Sale> GetSalesHistory()
        {
            return _context.Sales
                .Include(s => s.Member)
                .Include(s => s.SaleItems)
                    .ThenInclude(si => si.Product)
                .OrderByDescending(s => s.SaleDate)
                .ToList();
        }

        public IEnumerable<Sale> GetSalesByDateRange(DateTime start, DateTime end)
        {
            return _context.Sales
                .Include(s => s.Member)
                .Include(s => s.SaleItems)
                    .ThenInclude(si => si.Product)
                .Where(s => s.SaleDate >= start && s.SaleDate <= end)
                .OrderByDescending(s => s.SaleDate)
                .ToList();
        }

        public decimal GetTotalRevenue(DateTime start, DateTime end)
        {
            return _context.Sales
                .Where(s => s.SaleDate >= start && s.SaleDate <= end)
                .Sum(s => s.TotalAmount);
        }
    }
}
