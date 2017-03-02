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

        public void SaveLocation(location location)
        {
            if (location.locationId == 0)
            {
                context.location.Add(location);
            }
            else
            {
                context.location.Find(location.locationId).CopyFrom(location);
            }
            context.SaveChanges();
        }

        public bool DeleteLocation(location location)
        {
            try
            {
                context.location.Remove(location);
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
