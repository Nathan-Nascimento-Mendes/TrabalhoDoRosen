using Microsoft.AspNetCore.Mvc;
using TrabalhoDoRosen.Models;

namespace TrabalhoDoRosen.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> _produtos = new List<Product>();
        public IActionResult Index()
        {
            return View(_produtos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    product.Id = _produtos.Count > 0 ? _produtos.Max(p => p.Id) + 1 : 1;
                    _produtos.Add(product);
                    return RedirectToAction("Index");
                }
                return View(product);
            } catch
            {
                return View(product);
            }
        }

        public IActionResult Edit(int id)
        {
            var product = _produtos.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product updatedProduct)
        {
            if (ModelState.IsValid)
            {
                _produtos.Remove(_produtos.Where(p => p.Id == updatedProduct.Id).First());
                _produtos.Add(updatedProduct);
                return RedirectToAction("Index");
            }
                return View(updatedProduct);

        }

        public IActionResult Details(int id)
        {
            var product = _produtos.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        public IActionResult Delete(int id)
        {
            var product = _produtos.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirm(int id)
        {
            try
            {
                var product = _produtos.FirstOrDefault(p => p.Id == id);
                if (product == null)
                {
                    return NotFound("Index");
                }
                _produtos.Remove(product);
                return RedirectToAction("Index");
            }
            catch
            {

            }
            return RedirectToAction("Index");
        }
    }
}
