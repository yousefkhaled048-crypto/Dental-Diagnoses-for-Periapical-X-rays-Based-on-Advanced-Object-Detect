using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.BackgroundJobs.GeneralServices
{
    public interface IWaitingListJobService
    {
        Task ProcessWaitingListForAllDoctors();
    }
}
