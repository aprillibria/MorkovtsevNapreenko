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
using System.Windows.Shapes;

namespace demovibecode2027
{
    /// <summary>
    /// Логика взаимодействия для HomeWindow.xaml
    /// </summary>
    public partial class HomeWindow : Window
    {

        private bool _userRole;

        public HomeWindow(bool is_admin)
        {
            InitializeComponent();
            _userRole = is_admin;

            if (_userRole == true)
            {
                bt1.Visibility = Visibility.Visible;
            }
            else
            {
               
                bt1.Visibility = Visibility.Collapsed;
            }
        }

        private void bt1_Click(object sender, RoutedEventArgs e)
        {
            AdminWindow adminWindow = new AdminWindow();
            adminWindow.Show();
        }
    }
}
