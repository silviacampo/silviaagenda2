namespace CoreMVCApp.Models
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Infrastructure;
    using MySQL.Data.EntityFrameworkCore.Extensions;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// The entity framework context with a Employees DbSet
    /// </summary>
    public class AgendaContext : DbContext
    {
        public AgendaContext(DbContextOptions<AgendaContext> options)
        : base(options)
        {            
        }

        public DbSet<User> user { get; set; }
    }

    /// <summary>
    /// Factory class for AgendaContext
    /// </summary>
    //public class AgendaContextFactory : IDbContextFactory<AgendaContext>
    //{
    //    public AgendaContext Create(DbContextFactoryOptions options)
    //    {
    //        var optionsBuilder = new DbContextOptionsBuilder<AgendaContext>();
    //        optionsBuilder.UseMySQL("server=127.0.0.1;userid=root;pwd=;port=3306;database=agenda;sslmode=none;");

    //        //Ensure database creation
    //        var context = new AgendaContext(optionsBuilder.Options);
    //        context.Database.EnsureCreated();

    //        return context;
    //    }

    //    public AgendaContext Create(string connectionString)
    //    {
    //        var optionsBuilder = new DbContextOptionsBuilder<AgendaContext>();
    //        optionsBuilder.UseMySQL(connectionString);

    //        //Ensure database creation
    //        var context = new AgendaContext(optionsBuilder.Options);
    //        context.Database.EnsureCreated();

    //        return context;
    //    }
    //}

    /// <summary>
    /// A basic class for an User
    /// </summary>
    public class User
    {
        public User()
        {
        }

        public int id { get; set; }

        [MaxLength(20)]
        public string username { get; set; }

        [MaxLength(100)]
        public string email { get; set; }
    }
}
