using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Queries.GetReceptionistByEmail
{
    public class GetReceptionistByEmailQuery : IRequest<Result<ReceptionistDto>>
    {
        public string Email { get; set; } = default!;
    }

    public class ReceptionistDto
    {
        public int Id { get; set; }
        public string Email { get; set; } = default!;
        public string Name { get; set; } = default!;
    }
}
