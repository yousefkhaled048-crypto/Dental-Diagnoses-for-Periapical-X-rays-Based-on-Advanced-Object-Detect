using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Commands.RejectShiftChange
{
    public class RejectShiftChangeCommand : IRequest<Result<string>>
    {
        public int ReceptionistId { get; set; }

        public string Reason { get; set; } = string.Empty;
    }
}
