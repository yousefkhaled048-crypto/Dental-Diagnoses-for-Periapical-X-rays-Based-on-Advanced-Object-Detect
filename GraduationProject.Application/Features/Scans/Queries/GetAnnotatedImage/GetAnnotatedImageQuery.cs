using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Scans.Queries.GetAnnotatedImage
{
    public class GetAnnotatedImageQuery
       : IRequest<Result<string>>
    {
        public int Id { get; set; }

        public GetAnnotatedImageQuery(int id)
        {
            Id = id;
        }
    }
}
