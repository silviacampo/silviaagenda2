using CoreMVCAgenda.Domain.Entities;
using CoreMVCAgenda.Infrastructure;
using CoreMVCAgenda.Infrastructure.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CoreMVCAgenda.ViewComponents
{
    public class Calendar : ViewComponent
    {
        private AgendaContext context;
        private IEventRepository repository;

        public Calendar(AgendaContext cont, IEventRepository repo)
        {
            context = cont;
            repository = repo;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            int id = 0; 
            Int32.TryParse(HttpContext.Session.GetString("userId"),out id);
            List<aevent> events = await repository.Events.Where(e => e.userID == 0 || e.userID == id).OrderBy(e => e.startTime).ToListAsync();
            return View(events);
        }

    }
}
