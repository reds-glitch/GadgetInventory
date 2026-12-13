using GadgetInventory.Models;
using Microsoft.AspNetCore.Mvc;

namespace GadgetInventory.Controllers;

public class GadgetController : Controller
{
    private static readonly List<Gadget> gadgets = new();

    public IActionResult Index()
    {
        return View(gadgets);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Gadget gadget)
    {
        if (!ModelState.IsValid)
        {
            return View(gadget);
        }

        gadget.Id = gadgets.Count + 1;
        gadgets.Add(gadget);
        return RedirectToAction(nameof(Index));
    }
}