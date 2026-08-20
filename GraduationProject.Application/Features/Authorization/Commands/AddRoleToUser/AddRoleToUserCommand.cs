using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Authorization.Commands.AddRoleToUser
{
    public class AddRoleToUserCommand : IRequest<Result<string>>
    {
        public string userId { get; set; }
        public string roleId { get; set; }
    }
}
