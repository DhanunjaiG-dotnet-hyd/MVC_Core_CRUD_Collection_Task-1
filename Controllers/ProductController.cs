using Microsoft.AspNetCore.Mvc;
using MVC_Core_CRUD_Collection.Models;
using System.Reflection.Metadata.Ecma335;

namespace MVC_Core_CRUD_Collection.Controllers
{
    public class ProductController : Controller
    {
        IProductRepo _repo;
        public ProductController(IProductRepo repo)
        {
            _repo=repo;
        }

        public IActionResult Index()
        {
            List<Product> l = _repo.DisplayAllProducts();
            return View(l);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public IActionResult Create(Product p)
        {
            _repo.AddProduct(p);
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            Product p = _repo.DisplayProductById(id);
            return View(p);
        }

        public IActionResult Edit(int id)
        {
            Product p = _repo.DisplayProductById(id);
            return View(p);
        }

        [HttpPost]

        public IActionResult Edit(Product p)
        {
            _repo.UpdateProductPrice(p.Id, p.Price);

            return RedirectToAction("Index");
        }

        
        public IActionResult Delete(int id)
        {
            Product p = _repo.DisplayProductById(id);
            return View(p);
        }

        [HttpPost]

        public IActionResult Delete(Product p)
        {
            _repo.DeleteProduct(p.Id);
            return RedirectToAction("Index");
        }

    }
}
