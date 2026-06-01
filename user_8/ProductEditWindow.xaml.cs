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
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        private Product editProduct;

        public ProductEditWindow(Product? product = null)
        {
            InitializeComponent();
            editProduct = product;

            CategoryComboBox.ItemsSource = DbControl.GetCategories();
            ManufacturerComboBox.ItemsSource = DbControl.GetManufacturers();
            SupplierComboBox.ItemsSource = DbControl.GetSuppliers();

            if (editProduct == null)
            {
                Title = "Добавление товара";
                TitleTextBlock.Text = "Добавление товара";
                DeleteButton.Visibility = Visibility.Collapsed;
                IdTextBlock.Visibility = Visibility.Collapsed;
            } else
            {
                Title = "Редактирование товара";
                TitleTextBlock.Text = "Редактирование товара";
                DeleteButton.Visibility = Visibility.Visible;
                IdTextBlock.Visibility = Visibility.Visible;

                ProductId.Text = editProduct.Id.ToString();
                TitleTextBox.Text = editProduct.Title;
                ArticleTextBox.Text = editProduct.Article;
                UoMTextBox.Text = editProduct.Unit;
                PriceTextBox.Text = editProduct.Price.ToString();
                QuantityTextBox.Text = editProduct.Quantity.ToString();
                DiscountTextBox.Text = editProduct.Discount.ToString();
                DescriptionTextBox.Text = editProduct.Description;
                CategoryComboBox.SelectedValue = editProduct.CategoryId;
                ManufacturerComboBox.SelectedValue = editProduct.ManufacturerId;
                SupplierComboBox.SelectedValue = editProduct.SupplyId;

            }


        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (editProduct == null)
            {
                return;
            }

            if (!DbControl.CanDeleteProduct(editProduct))
            {
                MessageBox.Show("Невозможно удалить товар, так как он используется в заказах", "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Вы точно хотите удалить товар?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning
            );

            if (result == MessageBoxResult.Yes) { 
                DbControl.DeleteProduct(editProduct);

                MessageBox.Show(
                    "Товар удалён",
                    "Информация",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );

                Close();
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
