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
    /// Логика взаимодействия для RegisterPage.xaml
    /// </summary>
    public partial class RegisterPage : Page
    {
        User user = new User();
        public RegisterPage()
        {
            InitializeComponent();
            this.DataContext = user;
        }

        private void back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void regBtn_Click(object sender, RoutedEventArgs e)
        {
            if(user != null)
            {
                if(string.IsNullOrEmpty(user.Username) || string.IsNullOrEmpty(user.Email) 
                    || string.IsNullOrEmpty(user.Password) || string.IsNullOrEmpty(user.FullName))
                {
                    MessageBox.Show("Заполните пустые поля");
                }
                else
                {
                    user.Role = false;
                    DB.context.User.Add(user);
                    DB.context.SaveChanges();
                    MessageBox.Show("Успех");
                    NavigationService.Navigate(new pages.MainUserPage(user));
                }
                
            }
        }
    }
}
