using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.StartSession
{
    public class StartSessionCommand : IRequest<Result<string>>
    {
        public int SessionId { get; set; }
    }
}
