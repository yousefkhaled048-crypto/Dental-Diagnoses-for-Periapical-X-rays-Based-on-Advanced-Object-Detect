using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Admin.Commands.RejectDoctor
{
    public record RejectDoctorCommand(int DoctorId, string Reason)
       : IRequest<Result<string>>;
}
