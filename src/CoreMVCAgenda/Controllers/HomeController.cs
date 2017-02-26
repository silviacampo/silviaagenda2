using Microsoft.AspNetCore.Mvc;
using CoreMVCApp.Models;

namespace CoreMVCAgenda.Controllers
{
    public class HomeController : Controller
    {
        private AgendaContext _Context;
        public HomeController(AgendaContext context)
        {
            _Context = context;
            _Context.Database.EnsureCreated();
            
            //to the method
            ///********
            var entry = new User() { username = "John", email = "jonh@Winston" };

            context.Add(entry);
            context.SaveChanges();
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
            return View();
        }
    }
}
