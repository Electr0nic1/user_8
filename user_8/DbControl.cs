using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace user_8
{
    class DbControl
    {
        public static User? GetUsers(string? login, string? password)
        {
            using (User8Context ctx = new User8Context())
            {
                return ctx.Users.FirstOrDefault(user => user.Login == login && user.Password == password);
            }
        }

        public static List<Product> GetProducts()
        {
            using (User8Context ctx = new User8Context())
            {
                return ctx.Products
                    .Include(p => p.Category)
                    .Include(p => p.Manufacturer)
                    .Include(p => p.Supply)
                    .ToList();
            }
        }

        public static List<Category> GetCategories()
        {
            using (User8Context ctx = new User8Context())
            {
                return ctx.Categories.ToList();
            }
        }

        public static List<Manufacturer> GetManufacturers()
        {
            using (User8Context ctx = new User8Context())
            {
                return ctx.Manufacturers.ToList();
            }
        }

        public static List<Supplier> GetSuppliers()
        {
            using (User8Context ctx = new User8Context())
            {
                return ctx.Suppliers.ToList();
            }
        }

        public static List<Order> GetOrders()
        {
            using (User8Context ctx = new User8Context())
            {
                return ctx.Orders
                    .Include(o => o.User)
                    .Include(o => o.OrderProducts)
                    .Include(o => o.Delivery)
                    .Include(o => o.Status)
                    .ToList();
            }
        }

        public static List<Product> GetAllProducts()
        {
            using (User8Context db = new User8Context())
            {
                return db.Products.ToList();
            }
        }

        public static List<Status> GetStatuses()
        {
            using (User8Context db = new User8Context())
            {
                return db.Statuses.ToList();
            }
        }

        public static List<Delivery> GetDeliveries()
        {
            using (User8Context db = new User8Context())
            {
                return db.Deliveries.ToList();
            }
        }

        public static bool CanDeleteProduct(Product product)
        {
            using (User8Context db = new User8Context())
            {
                return !db.OrderProducts.Any(item => item.Article == product.Article);
            }
        }

        public static void DeleteProduct(Product product) {
            using (User8Context db = new User8Context())
            {
                Product existProduct = db.Products.FirstOrDefault(item => item.Id == product.Id);

                if (existProduct == null)
                {
                    return;
                }

                db.Products.Remove(existProduct);
                db.SaveChanges();
            }
        }
    }
}
