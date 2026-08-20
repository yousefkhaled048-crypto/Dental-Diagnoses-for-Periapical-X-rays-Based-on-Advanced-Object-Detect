using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Features.Allergies.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Allergies.Queries.GetAllAllergies
{
    public class GetAllAllergiesQuery : IRequest<Result<List<AllergyDto>>>
    {
    }
}
