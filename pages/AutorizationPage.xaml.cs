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
    /// Логика взаимодействия для AutorizationPage.xaml
    /// </summary>
    public partial class AutorizationPage : Page
    {
        User user = new User();
        public AutorizationPage()
        {
            InitializeComponent();
            this.DataContext = user;
        }

        private void loginBtn_Click(object sender, RoutedEventArgs e)
        {
            if(user != null)
            {
                if(string.IsNullOrEmpty(user.Username) || string.IsNullOrEmpty(user.Password))
                {
                    MessageBox.Show("Заполните пустые поля");
                }
                else
                {
                    foreach (var item in DB.context.User.ToList())
                    {
                        if(item.Username == user.Username && item.Password == user.Password)
                        {
                            if(item.Role == true)
                            {
                                NavigationService.Navigate(new pages.mainAdminPage(user));
                                MessageBox.Show("Успех");
                            }
                            else
                            {
                                NavigationService.Navigate(new pages.MainUserPage(user));
                                MessageBox.Show("Успех");
                            }
                        }
                    }
                }
                
            }
        }

        private void registerBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new pages.RegisterPage());
        }
    }
}
