using GraduationProject.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Infrastructure.Repositories
{
    public class ConversationRepository : GenericRepository<Data.Models.Conversation>, Application.Contracts.Repositories.IConversationRepository
    {
        public ConversationRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
