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
    /// Логика взаимодействия для ProductWindow.xaml
    /// </summary>
    public partial class ProductWindow : Window
    {
        private User currentUser;

        public ProductWindow(User? user = null)
        {
            InitializeComponent();

            currentUser = user;

            if (currentUser != null) { 
                FullName.Text = $"{currentUser.LastName} {currentUser.FirstName} {currentUser.Patronymic}";
            } else
            {
                FullName.Text = "Гость";
            }

            bool isAdmin = currentUser != null && currentUser.RoleId == 1;

            bool isAdminOrManager = currentUser != null && (currentUser.RoleId == 1 || currentUser.RoleId == 2);

            AddProductButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            OrderButton.Visibility = isAdminOrManager ? Visibility.Visible : Visibility.Collapsed;


            UpdateList();
        }

        private void UpdateList()
        {
            ProductListBox.ItemsSource = DbControl.GetProducts();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            ProductEditWindow addProductWindow = new ProductEditWindow();
            addProductWindow.ShowDialog();

            UpdateList();
        }

        private void ProductListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductListBox.SelectedItem == null)
            {
                return;
            }

            if (currentUser == null || currentUser.RoleId != 1)
            {
                return;
            }

            Product selectedProduct = (Product)ProductListBox.SelectedItem;

            ProductEditWindow editProductWindow = new ProductEditWindow(selectedProduct);
            editProductWindow.ShowDialog();

            ProductListBox.SelectedItem = null;

            UpdateList();
        }

        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            OrderWindow window = new OrderWindow(currentUser);
            window.ShowDialog();
        }


    }
}
