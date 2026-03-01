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

namespace TaskkManagement
{
    /// <summary>
    /// Interaction logic for LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        TaskManagementEntities db = new TaskManagementEntities();

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var user = db.Users.FirstOrDefault(u => u.Name == NameTxt.Text && u.Password == PassTxt.Password);

            if (user == null)
            {
                MessageBox.Show("Wrong Data");
                return;
            }

            if (user.Role == "Employee")
            {                NavigationService.Navigate(new ViewTasksPage(user.UserID));
            }
            else
            {
                NavigationService.Navigate(new UserManagement());
            }
        }
    }
}
