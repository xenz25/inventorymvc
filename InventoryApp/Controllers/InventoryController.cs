using InventoryApp.Data;
using InventoryApp.Models;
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
        return View(new Item());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddEditItemSubmit(Item inputItem)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Add Item";
            return View("AddItem", inputItem);
        }

        if (inputItem.Id > 0)
        {
            // Update existing item
            var existingItem = _inventoryDB.Items.Find(inputItem.Id);
            if (existingItem != null)
            {
                existingItem.Name = inputItem.Name;
                existingItem.Price = inputItem.Price;
                existingItem.StockCount = inputItem.StockCount;
                _inventoryDB.SaveChanges();
            }
        }
        else
        {
            // Add new item
            _inventoryDB.Items.Add(inputItem);
            _inventoryDB.SaveChanges();
        }

        return RedirectToAction("ViewItems");
    }

    public IActionResult EditItem()
    {
        ViewData["Title"] = "Edit Item";
        return View();
    }
}
