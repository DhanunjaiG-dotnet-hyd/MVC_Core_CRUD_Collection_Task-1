namespace MVC_Core_CRUD_Collection.Models
{
    public class ProductCRUD: IProductRepo
    {
        List<Product> products = new List<Product>()
        {
            new Product(){Id=1,Name="Laptop",Price=45000},
            new Product(){Id=2,Name="Mobile",Price=25000},
            new Product(){Id=3,Name="Tablet",Price=15000},
            new Product(){Id=4,Name="SmartWatch",Price=5000},
        };
        public void AddProduct(Product product)
        {
            int newid = products.Max(p => p.Id) + 1;
            product.Id = newid;
            products.Add(product);
        }
        public void DeleteProduct(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                products.Remove(product);
            }
        }

        public List<Product> DisplayAllProducts()
        {
            return products;
        }

        public Product DisplayProductById(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            return product;
        }

        public void UpdateProductPrice(int id, int price)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                product.Price = price;
            }
        }
    }
}
