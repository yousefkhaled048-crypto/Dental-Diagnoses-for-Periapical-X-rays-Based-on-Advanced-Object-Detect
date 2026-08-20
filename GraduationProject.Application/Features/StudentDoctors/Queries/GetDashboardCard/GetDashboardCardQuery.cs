using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Features.StudentDoctors.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetDashboardCard
{
    public class GetDashboardCardQuery : IRequest<Result<DashboardCardDto>>
    {
        
    }
}
