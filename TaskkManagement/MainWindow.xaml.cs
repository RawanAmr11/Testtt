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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        { 
            InitializeComponent();

            MainFrame.Navigate(new LoginPage());



            //SeedData();
        }

        TaskManagementEntities db = new TaskManagementEntities();

        void SeedData()
        {
            if (!db.Users.Any())
            {
                User u1 = new User()
                {
                    Name = "Employee1",
                    Password = "123",
                    Email = "emp@gmail.com",
                    Role = "Employee"
                };

                User u2 = new User()
                {
                    Name = "Manager1",
                    Password = "123",
                    Email = "manager@gmail.com",
                    Role = "Manager"
                };

                db.Users.Add(u1);
                db.Users.Add(u2);

                db.SaveChanges();
            }

            if (!db.Tasks.Any())
            {
                Task t1 = new Task()
                {
                    Title = "Frontend",
                    Description = "Finish login page",
                    Status = "Pending",
                    DueDate = DateTime.Now,
                    UserID = 1
                };

                Task t2 = new Task()
                {
                    Title = "Backend",
                    Description = "Add payment service",
                    Status = "In Progress",
                    DueDate = DateTime.Now,
                    UserID = 1
                };

                db.Tasks.Add(t1);
                db.Tasks.Add(t2);

                db.SaveChanges();
            }
        }

        
    }
}
