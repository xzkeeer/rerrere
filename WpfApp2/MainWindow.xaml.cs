using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp2.Models;

namespace WpfApp2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string _RoleUser;
        public MainWindow(string RoleUser)
        {
            InitializeComponent();
           _RoleUser = RoleUser;

            if (_RoleUser == "Менеджер" || _RoleUser == "Администратор")
            {
                RequestTabItem.Visibility = Visibility.Visible;
                LoadRequest();
            }
            else
            {
                RequestTabItem.Visibility = Visibility.Collapsed;
            }

            LoadTour();

        }

        private void LoadTour()
        {
            using (var context = new TestContext())
            {
                var tours = context.Tours
                    .Include(u => u.Country)
                    .Include(u => u.Requests)
                    .Include(u => u.TipsBus)
                    .ToList();
                TourListView.ItemsSource = tours;
            }
        }

        private void LoadRequest()
        {
            using (var context = new TestContext())
            {
                var request = context.Requests
                    .Include(u => u.StatusrRequest)
                    .Include(u => u.Tours)
                    .Include(u => u.Users)
                    .ToList();
                RequestListView.ItemsSource = request;
            }
        }




    }
}