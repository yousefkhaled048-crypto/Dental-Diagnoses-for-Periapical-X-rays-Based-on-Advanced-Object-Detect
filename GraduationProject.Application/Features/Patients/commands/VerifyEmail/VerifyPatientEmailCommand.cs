using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.commands.VerifyEmail
{
    public class VerifyPatientEmailCommand : IRequest<Result<AuthhDtoo>>
    {
        public string Email { get; set; }
        public string Code { get; set; }
    }
    public class AuthhDtoo
    {
        public string Message { get; set; }
        public string Token { get; set; }
    }
}
