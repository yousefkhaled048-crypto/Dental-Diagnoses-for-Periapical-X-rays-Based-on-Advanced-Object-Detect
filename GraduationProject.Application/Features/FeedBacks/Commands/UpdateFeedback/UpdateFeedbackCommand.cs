using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.FeedBacks.Commands.UpdateFeedback
{
    public class UpdateFeedbackCommand : IRequest<Result<string>>
    {
        public int FeedbackId { get; set; }
        public int AppointmentId { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; } = string.Empty;
    }
}
