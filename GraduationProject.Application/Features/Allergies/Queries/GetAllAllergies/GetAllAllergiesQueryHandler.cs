using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Features.Allergies.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Allergies.Queries.GetAllAllergies
{
    public class GetAllAllergiesQueryHandler
         : IRequestHandler<GetAllAllergiesQuery, Result<List<AllergyDto>>>
    {
        private readonly IUnitOfWork unitOfWork;

        public GetAllAllergiesQueryHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<Result<List<AllergyDto>>> Handle(
            GetAllAllergiesQuery request,
            CancellationToken cancellationToken)
        {
            var allergies = await unitOfWork.Allergies.Query()
                .Select(x => new AllergyDto
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .ToListAsync(cancellationToken);

            return Result<List<AllergyDto>>.Success(allergies);
        }
    }
}
