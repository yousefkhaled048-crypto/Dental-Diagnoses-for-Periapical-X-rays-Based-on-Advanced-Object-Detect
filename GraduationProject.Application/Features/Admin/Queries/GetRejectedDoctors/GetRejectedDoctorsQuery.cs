using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Features.Admin.Queries.GetVerifiedDoctors;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Admin.Queries.GetRejectedDoctors
{

    public record GetRejectedDoctorsQuery
      : IRequest<Result<List<VerifiedDoctorDto>>>;
}
