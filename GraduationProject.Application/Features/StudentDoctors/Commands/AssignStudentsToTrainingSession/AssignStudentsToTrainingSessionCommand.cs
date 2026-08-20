using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.AssignStudentsToTrainingSession
{
    public class AssignStudentsCommand : IRequest<Result<string>>
    {
        public int SessionId { get; set; }
        public List<int> StudentDoctorIds { get; set; }
    }
}
