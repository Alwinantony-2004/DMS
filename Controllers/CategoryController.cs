
using Microsoft.AspNetCore.Mvc;

namespace DMS.Controllers
{
    public class CategoryController : Controller
    {
        // Display all categories
        public IActionResult Index()
        {
            return View();
        }

        // Display Create Category page
        public IActionResult Create()
        {
            return View();
        }

        // Display Edit Category page
        public IActionResult Edit(int id)
        {
            return View();
        }

        // Display Delete Category page
        public IActionResult Delete(int id)
        {
            return View();
        }
    }
}
