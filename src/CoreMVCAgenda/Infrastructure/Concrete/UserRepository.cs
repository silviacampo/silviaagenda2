using CoreMVCAgenda.Domain.Entities;
using CoreMVCAgenda.Infrastructure.Abstract;
using System.Collections.Generic;
using System.Linq;

namespace CoreMVCAgenda.Infrastructure.Concrete
{
    public class UserRepository : IUserRepository
    {
        private AgendaContext context;

        public UserRepository(AgendaContext cont)
        {
            context = cont;
        }

        public IQueryable<user> Users
        {
            get
            {
                return context.user;
            }
        }

        public void SaveUser(user user)
        {
            if (user.userId == 0)
            {
                context.user.Add(user);
            }
            else
            {
                context.user.Find(user.userId).CopyFrom(user);
            }
            context.SaveChanges();
        }

        public void DeleteUser(user user)
        {
            context.user.Remove(user);
            context.SaveChanges();
        }

        public void AddUser(user user)
        {
            context.user.Add(user);
        }

        public user FindUser(int user_id)
        {
            return context.user.Single(u => u.userId == user_id);
        }

        public IEnumerable<user> ListUsers(int pageSize, int pageIndex)
        {
            return context.user.OrderBy(u => u.username).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
        }

        public void SubmitChanges()
        {
            context.SaveChanges();
        }
    }
}
