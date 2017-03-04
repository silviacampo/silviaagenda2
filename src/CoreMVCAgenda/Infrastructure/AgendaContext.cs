using CoreMVCAgenda.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CoreMVCAgenda.Infrastructure
{
    public class AgendaContext : DbContext
    {
        public AgendaContext(DbContextOptions<AgendaContext> options)
        : base(options)
        {
        }

        public DbSet<user> user { get; set; }
        public DbSet<location> location { get; set; }
        public DbSet<aevent> aevent { get; set; }
       // public DbSet<friend> friend { get; set; }
        public DbSet<comment> comment { get; set; }

        //public override int SaveChanges()
        //{
        //    try
        //    {
        //        return base.SaveChanges();
        //    }
        //    catch (DbEntityValidationException e)
        //    {
        //        //if (DEBUG) {
        //        var newException = new FormattedDbEntityValidationException(e);
        //        throw newException;
        //        //}

        //    }
        //}
    }
}
