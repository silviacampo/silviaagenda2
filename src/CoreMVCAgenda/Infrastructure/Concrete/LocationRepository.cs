using CoreMVCAgenda.Domain.Entities;
using CoreMVCAgenda.Infrastructure.Abstract;
using System;
using System.Linq;

namespace CoreMVCAgenda.Infrastructure.Concrete
{
    public class LocationRepository : ILocationRepository
    {
        private AgendaContext context;

        public LocationRepository(AgendaContext cont)
        {
            context = cont;
        }

        public IQueryable<location> Locations
        {
            get
            {
                return context.location;
            }
        }

        public async void SaveLocation(location location)
        {
            if (location.ID == 0)
            {
                context.location.Add(location);
            }
            else
            {
                context.location.Find(location.ID).CopyFrom(location);
            }
            await context.SaveChangesAsync();
        }

        public bool DeleteLocation(location location)
        {
            try
            {
                context.location.Remove(location);
                context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }

        }
    }
}
