using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VampireCovenTracker.Models;
using VampireCovenTracker.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace VampireCovenTracker.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context; 

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        public async Task<IActionResult> Index()
        {
       
            var covenData = await _context.Covens
                                        
                
                .Include(c => c.Vampires)                                         
                .Select(c => new 
                {
                                                
                    c.Id,                        
                    c.Name,                      
                    c.City,                    
                    VampireCount = c.Vampires.Count() 
                                            
                })
                                            .
                ToListAsync(); 

            return View(covenData);
        }


        // action to display vampires belonging to a specific coven
        public async Task<IActionResult> VampiresInCoven(int covenId)
        {
            // find the specific coven  
            var coven = await _context.Covens
                                        .Include(c => c.Vampires)
                                        .FirstOrDefaultAsync(c => c.Id == covenId);

            if (coven == null)
            {
                return NotFound();
            }


            return View(coven);
        }


        // GET: Displays the form for adding a new vampire.
        public IActionResult AddVampire(int covenId)
        {
            // create a new Vampire 
            
            var vampire = new Vampire { CovenId = covenId };
            return PartialView("_AddVampirePartial", vampire); 
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddVampire([Bind("Id,FullName,BirthYear,DateTurned,BloodTypePreference,CovenId")] Vampire vampire)
        {
            
            if (vampire.DateTurned.Year < vampire.BirthYear)
            {
                ModelState.AddModelError("", "A vampire cannot be turned before they were born.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(vampire);
                await _context.SaveChangesAsync();
                return RedirectToAction("VampiresInCoven", new { covenId = vampire.CovenId });
            }

            return PartialView("_AddVampirePartial", vampire);
        }


        //GET: vampire fix
        public async Task<IActionResult> EditVampire(int id)
        {
            var vampire = await _context.Vampires.FindAsync(id);
            if (vampire == null)
            {
                return NotFound();
            }
            return View(vampire);
        }

        //POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditVampire(int id, [Bind("Id,FullName,BirthYear,DateTurned,BloodTypePreference,CovenId")] Vampire vampire)
        {
            if (id != vampire.Id)
            {
                return NotFound();
            }

            if (vampire.DateTurned.Year < vampire.BirthYear)
            {
                ModelState.AddModelError("", "A vampire cannot be turned before they were born.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vampire);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("VampiresInCoven", new { covenId = vampire.CovenId });
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Vampires.Any(e => e.Id == vampire.Id))
                    {
                        return NotFound();
                    }
                    throw;
                }
            }

            return View(vampire);
        }

        //POST: delete vampire
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteVampire(int id)
        {
            var vampire = await _context.Vampires.FindAsync(id);
            if (vampire != null)
            {
                _context.Vampires.Remove(vampire);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("VampiresInCoven", new { covenId = vampire.CovenId });
        }


    }
}