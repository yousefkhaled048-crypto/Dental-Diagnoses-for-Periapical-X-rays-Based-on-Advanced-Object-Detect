using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.ContactSupervisor
{
    public class ContactSupervisorCommand:IRequest<Result<string>>
    {
        public string Subject { get; set; }

        public string Message { get; set; }
    }
}
