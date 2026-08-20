using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.FeedBacks.Commands.DeleteFeedback
{
    public class DeleteFeedbackCommand : IRequest<Result<string>>
    {
        public int AppointmentId { get; set; }
    }
}
