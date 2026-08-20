using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.commands.JoinWaitingList
{
    public record JoinWaitingListCommand(int DoctorId)
    : IRequest<Result<string>>;
}
