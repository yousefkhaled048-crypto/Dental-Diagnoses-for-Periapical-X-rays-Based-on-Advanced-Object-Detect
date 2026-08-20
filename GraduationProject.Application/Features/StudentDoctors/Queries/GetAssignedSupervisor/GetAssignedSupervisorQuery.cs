using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetAssignedSupervisor
{
    public class AssignedSupervisorDto
    {
        public string Name { get; set; }

        public string Email { get; set; }

        public string? Phone { get; set; }

        public string Specialty { get; set; }

        public string? ImageUrl { get; set; }
    }
    public class GetAssignedSupervisorQuery
       : IRequest<Result<AssignedSupervisorDto>>
    {
    }
}
