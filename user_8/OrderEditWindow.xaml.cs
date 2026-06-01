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
    /// Логика взаимодействия для OrderEditWindow.xaml
    /// </summary>
    public partial class OrderEditWindow : Window
    {
        private Order editOrder;
        private User currentUser;

        public OrderEditWindow(User? user = null, Order? order = null)
        {
            InitializeComponent();
            this.editOrder = order;
            this.currentUser = user;



            StatusComboBox.ItemsSource = DbControl.GetStatuses();
            DeliveryComboBox.ItemsSource = DbControl.GetDeliveries();

  

            if (editOrder == null)
            {
                Title = "Добавление заказа";
                TitleTextBlock.Text = "Добавление заказа";
                DeleteButton.Visibility = Visibility.Collapsed;

                OrderDatePicker.SelectedDate = DateTime.Now;
                DeliveryDatePicker.SelectedDate = DateTime.Now.AddDays(3);
            }
            else
            {
                Title = "Редактирование заказа";
                TitleTextBlock.Text = "Редактирование заказа";
                DeleteButton.Visibility = Visibility.Visible;

                ArticlesTextBox.Text = editOrder.Articles;

                StatusComboBox.SelectedValue = editOrder.StatusId;
                DeliveryComboBox.SelectedValue = editOrder.DeliveryId;

                OrderDatePicker.SelectedDate = editOrder.DateOrder.ToDateTime(TimeOnly.MinValue);
                DeliveryDatePicker.SelectedDate = editOrder.DateDelivery.ToDateTime(TimeOnly.MinValue);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
