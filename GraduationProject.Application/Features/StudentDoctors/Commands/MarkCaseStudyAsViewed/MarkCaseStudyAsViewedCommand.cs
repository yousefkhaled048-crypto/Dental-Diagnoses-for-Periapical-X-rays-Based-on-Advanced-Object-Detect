using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.MarkCaseStudyAsViewed
{
    public class MarkCaseStudyAsViewedCommand
       : IRequest<Result<ResponseMessage>>
    {
        public int CaseStudyId { get; set; }
    }
    public class ResponseMessage
    {
        public string CaseUrl { get; set; }
        public string Message { get; set; }
    }
}
