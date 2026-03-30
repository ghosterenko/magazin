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
    /// Логика взаимодействия для redactPage.xaml
    /// </summary>
    public partial class redactPage : Page
    {
        Product _product = new Product();
        int _index = 0;
        public redactPage(Product product, int index)
        {
            InitializeComponent();
            _product = product;
            _index = index;
            cbCategory.ItemsSource = DB.context.Category.ToList();
            this.DataContext = _product;
        }

        private void redBtn_Click(object sender, RoutedEventArgs e)
        {
            DB.context.Product.ToList()[_index] = _product;
            DB.context.SaveChanges();
            NavigationService.GoBack();
        }

        private void back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
