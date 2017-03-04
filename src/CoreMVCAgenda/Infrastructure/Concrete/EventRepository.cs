using CoreMVCAgenda.Domain.Entities;
using CoreMVCAgenda.Infrastructure.Abstract;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace CoreMVCAgenda.Infrastructure.Concrete
{
    public class EventRepository : IEventRepository
    {
        private AgendaContext context;

        public EventRepository(AgendaContext cont)
        {
            context = cont;
        }
        public IQueryable<aevent> Events
        {
            get
            {
                return context.aevent.Include(b => b.location).Include(b => b.user);
            }
        }
        public bool SaveEvent(aevent aevent)
        {
            if (aevent.aeventId == 0)
            {
                context.aevent.Add(aevent);
            }
            else
            {
                context.aevent.Find(aevent.aeventId).CopyFrom(aevent);
            }
            try
            {
                context.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public bool DeleteEvent(aevent aevent)
        {
            try
            {
                context.aevent.Remove(aevent);
                context.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                return false;
            }

        }
    }
}
