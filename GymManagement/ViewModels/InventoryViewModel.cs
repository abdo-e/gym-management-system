using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using GymManagement.Helpers;
using GymManagement.Models;
using GymManagement.Services;

namespace GymManagement.ViewModels
{
    public class InventoryViewModel : BaseViewModel
    {
        private readonly IInventoryService _inventoryService;
        private readonly IMemberService _memberService;

        private string _searchText = string.Empty;
        private string _categoryFilter = "All";
        private Product? _selectedProduct;
        private bool _isEditing;
        private Product _editingProduct = new();
        private bool _isSelling;
        private Sale _currentSale = new();
        private Member? _selectedMember;

        public InventoryViewModel(IInventoryService inventoryService, IMemberService memberService)
        {
            _inventoryService = inventoryService;
            _memberService = memberService;

            Products = new ObservableCollection<Product>();
            SalesHistory = new ObservableCollection<Sale>();
            Members = new ObservableCollection<Member>();
            Categories = new ObservableCollection<string> { "All", "Supplements", "Gear", "Drinks", "Other" };

            // Commands
            SearchCommand = new RelayCommand(_ => LoadProducts());
            AddProductCommand = new RelayCommand(_ => StartAddProduct());
            EditProductCommand = new RelayCommand(_ => StartEditProduct(), _ => SelectedProduct != null);
            DeleteProductCommand = new RelayCommand(_ => DeleteProduct(), _ => SelectedProduct != null);
            SaveProductCommand = new RelayCommand(_ => SaveProduct());
            CancelEditCommand = new RelayCommand(_ => CancelEdit());
            
            StartSaleCommand = new RelayCommand(_ => StartSale(), _ => SelectedProduct != null && SelectedProduct.StockQuantity > 0);
            ProcessSaleCommand = new RelayCommand(_ => ProcessSale());
            CancelSaleCommand = new RelayCommand(_ => CancelSale());

            LoadProducts();
            LoadSalesHistory();
            LoadMembers();
        }

        // Collections
        public ObservableCollection<Product> Products { get; }
        public ObservableCollection<Sale> SalesHistory { get; }
        public ObservableCollection<Member> Members { get; }
        public ObservableCollection<string> Categories { get; }

        // Properties
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                    LoadProducts();
            }
        }

        public string CategoryFilter
        {
            get => _categoryFilter;
            set
            {
                if (SetProperty(ref _categoryFilter, value))
                    LoadProducts();
            }
        }

        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set => SetProperty(ref _selectedProduct, value);
        }

        public bool IsEditing
        {
            get => _isEditing;
            set => SetProperty(ref _isEditing, value);
        }

        public Product EditingProduct
        {
            get => _editingProduct;
            set => SetProperty(ref _editingProduct, value);
        }

        public bool IsSelling
        {
            get => _isSelling;
            set => SetProperty(ref _isSelling, value);
        }

        public Sale CurrentSale
        {
            get => _currentSale;
            set => SetProperty(ref _currentSale, value);
        }

        public Member? SelectedMember
        {
            get => _selectedMember;
            set => SetProperty(ref _selectedMember, value);
        }

        // Commands
        public ICommand SearchCommand { get; }
        public ICommand AddProductCommand { get; }
        public ICommand EditProductCommand { get; }
        public ICommand DeleteProductCommand { get; }
        public ICommand SaveProductCommand { get; }
        public ICommand CancelEditCommand { get; }
        public ICommand StartSaleCommand { get; }
        public ICommand ProcessSaleCommand { get; }
        public ICommand CancelSaleCommand { get; }

        private void LoadProducts()
        {
            var products = _inventoryService.SearchProducts(SearchText, CategoryFilter);
            Products.Clear();
            foreach (var p in products)
            {
                Products.Add(p);
            }
        }

        private void LoadSalesHistory()
        {
            var sales = _inventoryService.GetSalesHistory();
            SalesHistory.Clear();
            foreach (var s in sales)
            {
                SalesHistory.Add(s);
            }
        }

        private void LoadMembers()
        {
            var members = _memberService.GetAll();
            Members.Clear();
            foreach (var m in members)
            {
                Members.Add(m);
            }
        }

        private void StartAddProduct()
        {
            EditingProduct = new Product();
            IsEditing = true;
        }

        private void StartEditProduct()
        {
            if (SelectedProduct == null) return;
            EditingProduct = new Product
            {
                Id = SelectedProduct.Id,
                Name = SelectedProduct.Name,
                Description = SelectedProduct.Description,
                Price = SelectedProduct.Price,
                StockQuantity = SelectedProduct.StockQuantity,
                Category = SelectedProduct.Category
            };
            IsEditing = true;
        }

        private void DeleteProduct()
        {
            if (SelectedProduct == null) return;
            _inventoryService.DeleteProduct(SelectedProduct.Id);
            LoadProducts();
        }

        private void SaveProduct()
        {
            if (string.IsNullOrWhiteSpace(EditingProduct.Name)) return;

            if (EditingProduct.Id == 0)
                _inventoryService.AddProduct(EditingProduct);
            else
                _inventoryService.UpdateProduct(EditingProduct);

            IsEditing = false;
            LoadProducts();
        }

        private void CancelEdit()
        {
            IsEditing = false;
        }

        private void StartSale()
        {
            if (SelectedProduct == null) return;
            CurrentSale = new Sale
            {
                MemberId = SelectedMember?.Id,
                TotalAmount = SelectedProduct.Price,
                SaleItems = new List<SaleItem>
                {
                    new SaleItem
                    {
                        ProductId = SelectedProduct.Id,
                        Product = SelectedProduct,
                        Quantity = 1,
                        UnitPrice = SelectedProduct.Price
                    }
                }
            };
            IsSelling = true;
        }

        private void ProcessSale()
        {
            try
            {
                if (SelectedMember != null)
                {
                    CurrentSale.MemberId = SelectedMember.Id;
                }
                
                _inventoryService.ProcessSale(CurrentSale);
                IsSelling = false;
                LoadProducts();
                LoadSalesHistory();
            }
            catch (Exception ex)
            {
                // Handle error (e.g. show message)
                Console.WriteLine(ex.Message);
            }
        }

        private void CancelSale()
        {
            IsSelling = false;
        }
    }
}
