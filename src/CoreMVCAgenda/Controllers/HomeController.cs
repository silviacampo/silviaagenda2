using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
using CoreMVCAgenda.Infrastructure;
using CoreMVCAgenda.Domain.Entities;
using Microsoft.AspNetCore.Diagnostics;

namespace CoreMVCAgenda.Controllers
{
    public class HomeController : Controller
    {
        private AgendaContext _Context;
        public HomeController(AgendaContext context)
        {
            _Context = context;
            _Context.Database.EnsureCreated();
        
        }

        public IActionResult Index()
        {
            ViewData["Message"] = CoreMVCAgenda.Resources.Home.homeIndexMsg;
            return View("Index");
        }

        public IActionResult About()
        {
            ViewData["Message"] = "";

            return View();
        }

        public IActionResult Contact()
        {
            ViewData["Message"] = "";

            return View();
        }

        public IActionResult Error()
        {
            var feature = this.HttpContext.Features.Get<IExceptionHandlerFeature>();
            return View("~/Views/Shared/Error.cshtml", feature?.Error);
        }
    }
}
