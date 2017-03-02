using CoreMVCAgenda.Domain.Entities;
using CoreMVCAgenda.Infrastructure.Abstract;
using System.Linq;

namespace CoreMVCAgenda.Infrastructure.Concrete
{
    public class CommentRepository : ICommentRepository
    {
        private AgendaContext context;

        public CommentRepository(AgendaContext cont)
        {
            context = cont;
        }
        public IQueryable<comment> Comments
        {
            get
            {
                return context.comment;
            }
        }
    }
}
