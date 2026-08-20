using GraduationProject.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Infrastructure.Repositories
{
    public class AIModelTrainingDetailRepository : GenericRepository<GraduationProject.Data.Models.AIModelTrainingDetails>, GraduationProject.Application.Contracts.Repositories.IAIModelTrainingDetailRepository
    {
        public AIModelTrainingDetailRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
