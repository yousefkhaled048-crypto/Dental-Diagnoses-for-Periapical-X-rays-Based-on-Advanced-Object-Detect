using GraduationProject.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Infrastructure.Repositories
{
    public class AIModelRepository : GenericRepository<GraduationProject.Data.Models.AIModel>, GraduationProject.Application.Contracts.Repositories.IAIModelRepository
    {
        public AIModelRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
