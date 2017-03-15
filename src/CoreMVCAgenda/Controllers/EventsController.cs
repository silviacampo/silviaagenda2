using CoreMVCAgenda.Infrastructure;
using CoreMVCAgenda.Infrastructure.Abstract;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CoreMVCAgenda.Domain.Entities;
using CoreMVCAgenda.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Authorization;

namespace CoreMVCAgenda.Controllers
{
    [Authorize]
    public class EventsController : Controller
    {
        private AgendaContext context;
        private IEventRepository repository;

        public EventsController(AgendaContext cont, IEventRepository repo)
        {
            context = cont;
            repository = repo;
        }

        //
        // GET: /Events/
        public int pageSize = 5;
        public ViewResult Index(int page = 1)
        {
            var allEvents = repository.Events.Where(e => User.Claims.First().Value == "" || e.user.username == User.Claims.First().Value).OrderByDescending(e => e.startTime).Skip((page - 1) * pageSize).ToList();
            var items = allEvents.Take(pageSize);
            ListViewModel<aevent> viewModel = new ListViewModel<aevent>
            { 
                Items = items,
                PagingInfo = new PagingInfo
                {
                    CurrentPage = page,
                    ItemsPerPage = pageSize,
                    TotalItems = User.Claims.First().Value == "" ? repository.Events.Count() : repository.Events.Where(e => e.user.username == User.Claims.First().Value).Count()
                },
                Current = User.Claims.First().Value
            };
           return View(viewModel);
        }

        public ViewResult Calendar(string id = "")
        {
            List<aevent> events = repository.Events.Where(e => id == "" || e.user.username == id).OrderBy(e => e.startTime).ToList();
            return View(events);
        }

        //
        // GET: /Events/Details/5

        public ActionResult Details(int id = 0)
        {
            aevent aevent = this.repository.Events.SingleOrDefault(a => a.aeventId == id);
            if (aevent == null)
            {
                return NotFound();
            }
            var test = HttpContext.Request.Path;
            var test1 = HttpContext.Request.Scheme;
            //UrlHelper url = new UrlHelper(HttpContext.Current.Request.RequestContext);
            return View(aevent);
        }

        //
        // GET: /Events/Create

        public ActionResult Create(string strStartTime)
        {
            //List<SelectListItem> users = getUsers();
            //ViewData["users"] = users;
            DateTime startTimeObj = DateTime.Now;
            if (strStartTime != null && strStartTime.Length > 0)
            {
                strStartTime = strStartTime.Replace('!', ':');
                startTimeObj = DateTime.Parse(strStartTime);
            }
            string useridSession = HttpContext.Session.GetString("userId");
            if (string.IsNullOrEmpty(useridSession))
            {
                int userId = Int32.Parse(useridSession);
                return View(new aevent { startTime = startTimeObj, userId = userId });

            }
            return View(new aevent { startTime = startTimeObj, userId = 0 });
        }

        //
        // POST: /Events/Create

        [HttpPost]
        public ActionResult Create(aevent aevent)
        {
            if (ModelState.IsValid)
            {
                if (this.repository.SaveEvent(aevent))
                {

                   // SendEventByEmail(emailsender, aevent);
                    return RedirectToAction("Index");
                }

            }
            //List<SelectListItem> users = getUsers();
            //ViewData["users"] = users;
            return View(aevent);
        }



        //
        // GET: /Events/Edit/5

        public ActionResult Edit(int id = 0)
        {
            aevent aevent = this.repository.Events.SingleOrDefault(a => a.aeventId == id);

            //List<SelectListItem> users = getUsers();
            //ViewData["users"] = users;
            if (aevent == null)
            {
                return NotFound();
            }
            aevent.userId = Int32.Parse(HttpContext.Session.GetString("userId"));
            return View(aevent);
        }

        //
        // POST: /Events/Edit/5

        [HttpPost]
        public ActionResult Edit(aevent aevent)
        {
            if (ModelState.IsValid)
            {
                if (this.repository.SaveEvent(aevent))
                {
                    //SendEventByEmail(emailsender, aevent);

                    return RedirectToAction("Index");
                }
            }
            //List<SelectListItem> users = getUsers();
            //ViewData["users"] = users;
            return View(aevent);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult EditDate(int id, string strStartTime, string strEndTime)
        {
            aevent aevent = this.repository.Events.SingleOrDefault(a => a.aeventId == id);
            if (aevent == null)
            {
                return Json(false);
            }
            else
            {
                if (strStartTime != null && strStartTime.Length > 0)
                {
                    aevent.startTime = DateTime.Parse(strStartTime);
                }
                if (strEndTime != null && strEndTime.Length > 0)
                {
                    aevent.endTime = DateTime.Parse(strEndTime);
                }

                if (this.repository.SaveEvent(aevent))
                {

                    //SendEventByEmail(emailsender, aevent);

                    return Json(true);
                }
                else
                {
                    return Json(false);
                }
            }
        }

        //
        // GET: /Events/Delete/5

        public ActionResult Delete(int id = 0)
        {
            aevent aevent = this.repository.Events.SingleOrDefault(a => a.aeventId == id);
            if (aevent == null)
            {
                return NotFound();
            }
            return View(aevent);
        }

        //
        // POST: /Events/Delete/5

        //[HttpPost, ActionName("Delete")]
        //public ActionResult DeleteConfirmed(int id)
        //{
        //    aevent aevent = this.repository.Events.SingleOrDefault(a => a.id == id);
        //    this.repository.DeleteEvent(aevent);

        //    if (User.Claims.First().Value == "admin")
        //    {
        //        return RedirectToAction("Index");
        //    }
        //    else
        //    {
        //        return RedirectToAction("Index", new { controller = "Home" });
        //    }
        //}

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public JsonResult DeleteConfirmed(int id)
        {
            aevent aevent = repository.Events.SingleOrDefault(l => l.aeventId == id);
            if (repository.DeleteEvent(aevent))
            {
                return Json(true);
            }
            else
            {
                return Json(false);
            }

        }

        //protected override void Dispose(bool disposing)
        //{
        //    //db.Dispose();
        //    base.Dispose(disposing);
        //}


        //private void SendEventByEmail(IEmailSender emailsender, aevent aevent)
        //{
        //    emailsender.SendMail(aevent);
        //}

        public JsonResult IsStartingDateAvailable(int userid, string startingDate)
        {
            DateTime parsedDate;
            if (!DateTime.TryParse(startingDate, out parsedDate))
            {
                return Json("Please enter a valid date");
            }
            else if (!repository.Events.Any(u => u.userId == userid && u.startTime == parsedDate))
            {
                return Json(true);
            }
            else
            {
                string msg = String.Format("{0} is not available.", startingDate.ToString());
                return Json(msg);
            }
        }

        public JsonResult IsStartDateValid(DateTime startTime, DateTime? endTime, int id = 0)
        {
            if (id == 0)
            {
                if (startTime < DateTime.Now)
                {
                    return Json(Resources.Events.eventStartTimeFutureDateMsg);
                }
            }

            if (endTime != null)
            {
                if (startTime.CompareTo((DateTime)endTime) >= 0)
                {
                    return Json(Resources.Events.eventEndTimeGreaterStartTime);
                }
            }

            return Json(true);
        }

        public JsonResult IsEndDateValid(DateTime startTime, DateTime? endTime, int id = 0)
        {
            if (endTime != null)
            {
                if (id == 0)
                {
                    if (endTime < DateTime.Now)
                    {
                        return Json(Resources.Events.eventEndTimeFutureDateMsg);
                    }
                }
                if (startTime.CompareTo((DateTime)endTime) >= 0)
                {
                    return Json(Resources.Events.eventEndTimeGreaterStartTime);
                }
            }

            return Json(true);
        }

        //private List<SelectListItem> getUsers()
        //{
        //    if (TempData["users"] == null)
        //    {
        //        //List<SelectListItem> users = (from u in db.users.AsEnumerable()
        //        //                               select new SelectListItem() { Text = u.username, Value = u.id.ToString() }).ToList();
        //        // users.Add(new SelectListItem() { Text = "Choose", Value = "0" });
        //        // TempData["users"] = users;
        //    }
        //    return (List<SelectListItem>)TempData["users"];
        //}
    }
}
