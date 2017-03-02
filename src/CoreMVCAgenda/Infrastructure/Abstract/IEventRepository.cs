using CoreMVCAgenda.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CoreMVCAgenda.Infrastructure.Abstract
{
    public interface IEventRepository
    {
        IQueryable<aevent> Events { get; }

        bool SaveEvent(aevent aevent);
        bool DeleteEvent(aevent aevent);
    }
}
