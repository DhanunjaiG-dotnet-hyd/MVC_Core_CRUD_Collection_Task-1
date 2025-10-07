namespace MVC_Core_CRUD_Collection.Models
{
    public interface IProductRepo
    {
        public List<Product> DisplayAllProducts();

        public Product DisplayProductById(int id);

        public void AddProduct(Product product);

        public void UpdateProductPrice(int id,int price);

        public void DeleteProduct(int id);
    }
}
