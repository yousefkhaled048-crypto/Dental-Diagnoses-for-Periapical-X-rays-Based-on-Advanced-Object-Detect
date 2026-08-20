using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Doctors.Commands.UpdateConsultationPrice
{
    public class UpdateConsultationPriceCommand : IRequest<Result<string>>
    {
        public decimal Price { get; set; }
    }
}
