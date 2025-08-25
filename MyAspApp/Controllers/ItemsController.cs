using Microsoft.AspNetCore.Mvc;
using MyAspApp.Models;

namespace MyAspApp.Controllers
{
    public class ItemsController : Controller
    {
        public IActionResult Overview()
        {
            var item = new Item() { Name = "keyboard" };
            return View(item);
        }

        // we can use IActionResult
        // ViewResult
        // ContentResult like that to return defference type of values

        public IActionResult Edit(int id)
        {
            var item = new Item() { ID = id, Name = "keyboard" };
            return Content("id = " + id);
        }

    }
}