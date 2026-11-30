
using Microsoft.AspNetCore.Mvc;

namespace DMS.Controllers
{
    public class DocumentController : Controller
    {
        // Display all documents
        public IActionResult Index()
        {
            return View();
        }

        // Display Upload Document page
        public IActionResult Upload()
        {
            return View();
        }

        // Display Document Search page
        public IActionResult Search()
        {
            return View();
        }

        // Display Document Details page
        public IActionResult Details(int id)
        {
            return View();
        }

        // Display Delete Document page
        public IActionResult Delete(int id)
        {
            return View();
        }
    }
}
