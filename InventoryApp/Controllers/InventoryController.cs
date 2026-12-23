using InventoryApp.Data;
using Microsoft.AspNetCore.Mvc;

namespace InventoryApp.Controllers;

public class InventoryController : Controller
{
    private readonly InventoryDBContext _inventoryDB;

    public InventoryController(InventoryDBContext inventoryDB)
    {
        _inventoryDB = inventoryDB;
    }

    public IActionResult ViewItems()
    {
        ViewData["Title"] = "Inventory";
        var items = _inventoryDB.Items.ToList();
        return View(items);
    }

    public IActionResult AddItem()
    {
        ViewData["Title"] = "Add Item";
        return View();
    }

    public IActionResult AddEditItemSubmit()
    {
        return RedirectToAction("ViewItems");
    }

    public IActionResult EditItem()
    {
        ViewData["Title"] = "Edit Item";
        return View();
    }
}
