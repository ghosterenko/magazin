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
    /// Логика взаимодействия для mainAdminPage.xaml
    /// </summary>
    public partial class mainAdminPage : Page
    {
        User _user = new User();
        public mainAdminPage(User user)
        {
            InitializeComponent();
            grids.ItemsSource = DB.context.Product.ToList();
            _user = user;
        }


        private void add_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new pages.addPage());
            grids.ItemsSource = DB.context.Product.ToList();
        }

        private void redact_Click(object sender, RoutedEventArgs e)
        {
            if (grids.SelectedIndex != -1)
            {
                NavigationService.Navigate(new pages.redactPage(DB.context.Product.ToList()[grids.SelectedIndex] as Product, grids.SelectedIndex));
            }
            else
            {
                MessageBox.Show("Выбирете товар для редактирования");
            }
        }

        private void remove_Click(object sender, RoutedEventArgs e)
        {
            if(grids.SelectedIndex != -1)
            {
                if(MessageBox.Show("Вы точно хотите удалить данный товар?", "Удаление", MessageBoxButton.YesNo) 
                    == MessageBoxResult.Yes)
                {
                    DB.context.Product.ToList().RemoveAt(grids.SelectedIndex);
                    DB.context.SaveChanges();
                    grids.ItemsSource = DB.context.Product.ToList();
                }
            }
        }
    }
}
