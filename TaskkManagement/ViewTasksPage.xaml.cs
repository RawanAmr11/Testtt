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
    /// Interaction logic for ViewTasksPage.xaml
    /// </summary>
    public partial class ViewTasksPage : Page
    {

        TaskManagementEntities db = new TaskManagementEntities();

        int currentUser;

        public ViewTasksPage(int userId)
        {
            InitializeComponent();

            currentUser = userId;

            LoadData();

        }

        void LoadData()  // B load el data mn el database w b7otha fe el data grid
        {
            dgPending.ItemsSource =  // Bgeb el tasks el pending fe first DG
                db.Tasks.Where(x =>
                x.UserID == currentUser &&
                x.Status != "Completed").ToList();

            dgCompleted.ItemsSource =
                db.Tasks.Where(x =>
                x.Status == "Completed" &&
                x.UserID == currentUser).ToList();
        }


        private void Save_Click(object sender, RoutedEventArgs e)
        {
            int id = int.Parse(txtTaskID.Text); //Bgeb el id mn el text box
            var task = db.Tasks.FirstOrDefault(x=>x.TaskID == id); //Bgeb el task mn el database 3la asas el id

            task.Status = (cbStatus.SelectedValue).ToString();// B7dd el status el gdida mn el combo box w b7otha fe el task

            db.SaveChanges(); // B save el tagdeedat fe el database
            LoadData(); // B reload el data 3ashan yban el tagdeedat
        }




    }
}
