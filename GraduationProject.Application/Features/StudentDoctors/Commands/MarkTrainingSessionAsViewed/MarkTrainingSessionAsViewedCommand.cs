using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.MarkTrainingSessionAsViewed
{
    public class MarkTrainingSessionAsViewedCommand : IRequest<Result<string>>
    {
        public int TrainingSessionId { get; set; }
    }
}
