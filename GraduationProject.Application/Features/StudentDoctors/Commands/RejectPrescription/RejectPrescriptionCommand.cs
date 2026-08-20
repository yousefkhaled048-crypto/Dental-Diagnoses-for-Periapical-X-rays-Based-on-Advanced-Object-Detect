using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.RejectPrescription
{
    public class RejectPrescriptionCommand
      : IRequest<Result<string>>
    {
        public int PrescriptionId { get; set; }

        public string RejectionReason { get; set; } = string.Empty;
    }
}
