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
    /// Логика взаимодействия для addPage.xaml
    /// </summary>
    public partial class addPage : Page
    {
        Product product = new Product();
        public addPage()
        {
            InitializeComponent();
            cbCategory.ItemsSource = DB.context.Category.ToList();
            this.DataContext = product;
        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
            DB.context.Product.Add(product);
            DB.context.SaveChanges();
            NavigationService.GoBack();
        }

        private void back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
