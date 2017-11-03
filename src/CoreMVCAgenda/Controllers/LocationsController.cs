using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CoreMVCAgenda.Infrastructure;
using CoreMVCAgenda.Infrastructure.Abstract;
using CoreMVCAgenda.Models;
using CoreMVCAgenda.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

// For more information on enabling MVC for empty projects, visit http://go.microsoft.com/fwlink/?LinkID=397860

namespace CoreMVCAgenda.Controllers
{
    [Authorize]
    public class LocationsController : Controller
    {
        private AgendaContext context;
        private ILocationRepository repository;

        public LocationsController(AgendaContext cont, ILocationRepository repo)
        {
            context = cont;
            repository = repo;
        }
        //
        // GET: /Locations/
        public int pageSize = 5;
        public async Task<ActionResult> Index(int page = 1)
        {
            var allLocations = await repository.Locations.Where(l => User.Claims.First(c => c.Type == "Name").Value == "" || l.user.username == User.Claims.First(c => c.Type == "Name").Value).OrderBy(l => l.description).ToListAsync();
            var items = allLocations.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            ListViewModel<location> viewModel = new ListViewModel<location>
            {
                Items = items,
                PagingInfo = new PagingInfo
                {
                    CurrentPage = page,
                    ItemsPerPage = pageSize,
                    TotalItems = User.Claims.First(c => c.Type == "Name").Value == "" ? repository.Locations.Count() : repository.Locations.Where(e => e.user.username == User.Claims.First().Value).Count()
                },
                Current = User.Claims.First(c => c.Type == "Name").Value
            };

            return View(viewModel);
        }

        //
        // GET: /Locations/Details/5

        public async Task<ActionResult> Details(int id = 0)
        {
            location location = await repository.Locations.SingleAsync(l => l.ID == id);
            if (location == null)
            {
                return NotFound();
            }
            return View(location);
        }

        //
        // GET: /Locations/Create

        public ActionResult Create()
        {
            location l = new location();
            l.userID = Int32.Parse(User.Claims.First(c => c.Type == "User_Id").Value);
            return View(l);
        }

        //
        // POST: /Locations/Create

        [HttpPost]
        public async Task<ActionResult> Create(location location)
        {
            if (ModelState.IsValid)
            {
                this.repository.SaveLocation(location);
                return RedirectToAction("Index");
            }

            return View(location);
        }

        //
        // GET: /Locations/Edit/5

        public ActionResult Edit(int id = 0)
        {
            location location = repository.Locations.Single(l => l.ID == id);
            if (location == null)
            {
                return NotFound();
            }
            location.userID = Int32.Parse(User.Claims.First(c => c.Type == "User_Id").Value);
            return View(location);
        }

        //
        // POST: /Locations/Edit/5

        [HttpPost]
        public async Task<ActionResult> Edit(Domain.Entities.location location)
        {
            if (ModelState.IsValid)
            {
                this.repository.SaveLocation(location);
                return RedirectToAction("Index");
            }
            return View(location);
        }

        ////
        //// GET: /Locations/Delete/5

        //public PartialViewResult Delete(int id = 0)
        //{
        //    location location = repository.Locations.Single(l => l.ID == id);
        //    if (location == null)
        //    {
        //        //return HttpNotFound();
        //    }
        //    return PartialView(location);
        //}

        //
        // POST: /Locations/Delete/5

        //[HttpPost, ActionName("Delete")]
        //public ActionResult DeleteConfirmed(int id)
        //{
        //    location location = repository.Locations.SingleOrDefault(l => l.id == id);
        //    repository.DeleteLocation(location);
        //    return RedirectToAction("Index");
        //}

        [HttpPost, ActionName("DeleteAJAX")]
        [ValidateAntiForgeryToken]
        public JsonResult DeleteConfirmed(int id)
        {
            location location = repository.Locations.SingleOrDefault(l => l.ID == id);
            if (repository.DeleteLocation(location))
            {
                return Json(true);
            }
            else
            {
                return Json(false);
            }

        }

        protected override void Dispose(bool disposing)
        {
            // repository.Dispose();
            base.Dispose(disposing);
        }

        public JsonResult IsCityCountryAvailable(string address, string city, string country, int user_id, int id = 0)
        {
            if (!repository.Locations.Any(l => l.address == address && l.city == city && l.country == country && l.userID == user_id && l.ID != id))
            {
                return Json(true);
            }
            else
            {
                string msg = String.Format("{0} already exists.", city);
                return Json(msg);
            }
        }

        public JsonResult GetAJAX(string term = "")
        {
            dterm = term.ToLower();
            var allLocations = repository.Locations.ToList();
            var selectedLocations = allLocations.Where(l => l.description.ToLower().Contains(term) || l.city.ToLower().Contains(term) || (!string.IsNullOrEmpty(l.address) && l.address.ToLower().Contains(term))).ToList();
            var selectedValues = selectedLocations.Select(l => new { label = l.label, id = l.ID });
            return Json(selectedValues);
        }
    }
}
