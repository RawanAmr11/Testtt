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
    /// Interaction logic for UserManagement.xaml
    /// </summary>
    public partial class UserManagement : Page
    {

        TaskManagementEntities db = new TaskManagementEntities();
        public UserManagement()
        {
            InitializeComponent();
        } 


        void loadUsers()
        {
            dgUsers.ItemsSource = db.Users.ToList();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Task t = new Task();

            t.Title = txtTitle.Text;
            t.Status =
              (cbMngStatus.SelectedItem as ComboBoxItem)
              .Content.ToString();

            t.DueDate = DateTime.Now;
            t.UserID = 1;

            db.Tasks.Add(t);

            db.SaveChanges();

            loadUsers();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var task = dgUsers.SelectedItem as Task;

            db.Tasks.Remove(task);

            db.SaveChanges();

            loadUsers();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            var task = dgUsers.SelectedItem as Task;

            task.Title = txtTitle.Text;

            db.SaveChanges();

            loadUsers();

        }
    }
}
