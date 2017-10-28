using CoreMVCAgenda.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CoreMVCAgenda.Infrastructure.Abstract
{
    public interface ILocationRepository
    {
        IQueryable<location> Locations { get; }

        bool SaveLocation(location location);
        bool DeleteLocation(location location);
    }
}
