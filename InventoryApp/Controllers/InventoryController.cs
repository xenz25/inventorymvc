using Microsoft.AspNetCore.Mvc;

namespace InventoryApp.Controllers;

public class InventoryController : Controller
{
    public IActionResult ViewItems()
    {
        ViewData["Title"] = "Inventory";
        return View();
    }

    public IActionResult AddItem()
    {
        ViewData["Title"] = "Add Item";
        return View();
    }

    public IActionResult AddItemSubmit()
    {
        return RedirectToAction("ViewItems");
    }

    public IActionResult EditItem()
    {
        return RedirectToAction("ViewItems");
    }

}
