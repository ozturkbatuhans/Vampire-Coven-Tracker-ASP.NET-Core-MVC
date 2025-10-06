using Microsoft.AspNetCore.Mvc;
using VampireCovenTracker.Data;
using VampireCovenTracker.Models;

namespace VampireCovenTracker.Controllers
{
    public class CovenController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CovenController(ApplicationDbContext context)
        {
            _context = context;
        }

        // List
        public IActionResult Index()
        {
            var covens = _context.Covens.ToList();
            return View(covens);
        }

        // Create GET
        public IActionResult Create()
        {
            return View(new Coven());
        }

        // create POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Coven coven)
        {
            if (coven.Founded > DateTime.Today)
            {
                ModelState.AddModelError("", "Founded date cannot be in the future.");
            }

            if (ModelState.IsValid)
            {
                _context.Covens.Add(coven);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(coven);
        }

        // edit GET
        public IActionResult Edit(int id)
        {
            var coven = _context.Covens.Find(id);
            if (coven == null)
                return NotFound();

            return View(coven);
        }

        // edit POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Coven coven)
        {
            if (id != coven.Id)
                return NotFound();

            if (coven.Founded > DateTime.Today)
            {
                ModelState.AddModelError("", "Founded date cannot be in the future.");
            }

            if (ModelState.IsValid)
            {
                _context.Covens.Update(coven);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(coven);
        }

        // delete POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var coven = _context.Covens.Find(id);
            if (coven != null)
            {
                _context.Covens.Remove(coven);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

    }
}
