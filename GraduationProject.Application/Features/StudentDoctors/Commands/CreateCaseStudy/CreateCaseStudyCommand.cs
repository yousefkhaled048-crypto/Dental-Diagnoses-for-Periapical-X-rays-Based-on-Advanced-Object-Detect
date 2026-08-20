using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.CreateCaseStudy
{
    using global::GraduationProject.Application.Common.Results;
    using global::GraduationProject.Data.Models;
    using MediatR;
    using Microsoft.AspNetCore.Http;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace GraduationProject.Data.Models
    {
        public class CreateCaseStudyCommand : IRequest<Result<string>>
        {
            public string Title { get; set; }
            public string? Description { get; set; }
            public IFormFile? ScanUrl { get; set; }
        }
    }

}
