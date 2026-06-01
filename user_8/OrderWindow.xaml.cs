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

namespace user_8
{
    /// <summary>
    /// Логика взаимодействия для OrderWindow.xaml
    /// </summary>
    public partial class OrderWindow : Window
    {
        private User currentUser;
        public OrderWindow(User user)
        {
            InitializeComponent();

            currentUser = user;

            bool isAdmin = currentUser.RoleId == 1;

            AddOrderButton.Visibility = isAdmin? Visibility.Visible : Visibility.Collapsed;


            UpdateList();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void OrderListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (OrderListBox.SelectedItem == null)
            {
                return;
            }

            if (currentUser.RoleId != 1)
            {
                return;
            }

            Order selectedOrder = (Order)OrderListBox.SelectedItem;

            OrderEditWindow window = new OrderEditWindow(currentUser, selectedOrder);
            window.Owner = this;
            window.ShowDialog();

            OrderListBox.SelectedItem = null;

            UpdateList();
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            OrderEditWindow addOrderWindow = new OrderEditWindow(currentUser);
            addOrderWindow.ShowDialog();

            UpdateList();
        }

        private void UpdateList()
        {
            OrderListBox.ItemsSource = DbControl.GetOrders();
        }

    }
}
