using ECommerceApp.Data;
using ECommerceApp.Models;
using System.Linq;
using System.Windows;

namespace ECommerceApp
{
    public partial class MainWindow : Window
    {
        private ECommerceContext _context;
        private Cart _cart;

        public MainWindow()
        {
            InitializeComponent();
            _context = new ECommerceContext();

            // تأكد من وجود كارت
            _cart = _context.Carts.FirstOrDefault();
            if (_cart == null)
            {
                _cart = new Cart();
                _context.Carts.Add(_cart);
                _context.SaveChanges();
            }

            LoadProducts();
            LoadCart();
        }

        private void LoadProducts()
        {
            ProductGrid.ItemsSource = _context.Products.ToList();
        }

        private void LoadCart()
        {
            var items = _context.CartItems.Where(ci => ci.CartId == _cart.Id)
                                          .Select(ci => new
                                          {
                                              ci.Product,
                                              ci.Quantity
                                          })
                                          .ToList();

            CartGrid.ItemsSource = items;

            decimal total = items.Sum(i => i.Product.Price * i.Quantity);
            TotalText.Text = $"Total: ${total:F2}";
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (ProductGrid.SelectedItem is Product selectedProduct)
            {
                var existing = _context.CartItems
                    .FirstOrDefault(ci => ci.CartId == _cart.Id && ci.ProductId == selectedProduct.Id);

                if (existing != null)
                {
                    existing.Quantity++;
                }
                else
                {
                    _context.CartItems.Add(new CartItem
                    {
                        CartId = _cart.Id,
                        ProductId = selectedProduct.Id,
                        Quantity = 1
                    });
                }

                _context.SaveChanges();
                LoadCart();
            }
            else
            {
                MessageBox.Show("Please select a product first.");
            }
        }
    }
}
