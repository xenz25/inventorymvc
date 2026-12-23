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

    [HttpGet]
    public IActionResult ViewItems()
    {
        ViewData["Title"] = "Inventory";
        var items = _inventoryDB.Items.ToList();

        return View(items);
    }

    [HttpGet]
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
            var isEditing = inputItem.Id > 0;
            ViewData["Title"] = isEditing ? "Edit Item" : "Add Item";
            return View(isEditing ? "EditItem" : "AddItem", inputItem);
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

        return RedirectToAction(nameof(ViewItems));
    }
    
    [HttpGet]
    public IActionResult EditItem(int id)
    {
        ViewData["Title"] = "Edit Item";
        var item = _inventoryDB.Items.Find(id);
        if (item == null)
        {
            // when item id is invalid we redirect to view items page
            return RedirectToActionPermanent(nameof(ViewItems));
        }

        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteItem(int id)
    {
        var item = _inventoryDB.Items.Find(id);
        if (item == null)
        {
            // when item id is invalid we redirect to view items page
            return RedirectToActionPermanent(nameof(ViewItems));
        }

        _inventoryDB.Items.Remove(item);
        _inventoryDB.SaveChanges();

        return RedirectToAction(nameof(ViewItems));
    }
}
