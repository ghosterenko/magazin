using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace magaz.pages
{
    /// <summary>
    /// Логика взаимодействия для MainUserPage.xaml
    /// </summary>
    public partial class MainUserPage : Page
    {
        User _user = new User();
        Cart cart = new Cart();
        public MainUserPage(User user)
        {
            InitializeComponent();
            grids.ItemsSource = DB.context.Product.ToList();
            _user = user;
        }

        private void korzinaBtn_Click(object sender, RoutedEventArgs e)
        {
            var cartItems = DB.context.CartItem
                .Where(ci => ci.IdCart == cart.Id)
                .ToList();

            grids.Columns.Clear();
            grids.Columns.Add(new DataGridTextColumn()
            {
                Header = "Название",
                Binding = new Binding("Product.Name")
            });
            grids.Columns.Add(new DataGridTextColumn()
            {
                Header = "Цена",
                Binding = new Binding("Product.Price")
            });
            grids.Columns.Add(new DataGridTextColumn()
            {
                Header = "Кол-во",
                Binding = new Binding("Count")
            });
            grids.ItemsSource = cartItems;
        }

        private void productTable_Click(object sender, RoutedEventArgs e)
        {
            grids.Columns.Clear();
            grids.Columns.Add(new DataGridTextColumn()
            {
                Header = "Название",
                Binding = new Binding("Name")
            });
            grids.Columns.Add(new DataGridTextColumn()
            {
                Header = "Описание",
                Binding = new Binding("Descrip")
            });
            grids.Columns.Add(new DataGridTextColumn()
            {
                Header = "Цена",
                Binding = new Binding("Price")
            });
            grids.ItemsSource = DB.context.Product.ToList();
        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
            Product selectedProduct = grids.SelectedItem as Product;

            if (selectedProduct == null)
            {
                MessageBox.Show("Выберите товар");
                return;
            }


            CartItem items = DB.context.CartItem
                .FirstOrDefault(c => c.IdCart == cart.Id && c.IdProduct == selectedProduct.Id);

            if (items != null)
            {
                items.Count++;
            }
            else
            {
                CartItem item = new CartItem();
                item.IdCart = cart.Id;
                item.IdProduct = selectedProduct.Id;
                item.Count = 1;
                DB.context.CartItem.Add(item);
                DB.context.SaveChanges();
            }

            
            MessageBox.Show("Товар добавлен в корзину");

        }
    }
}
