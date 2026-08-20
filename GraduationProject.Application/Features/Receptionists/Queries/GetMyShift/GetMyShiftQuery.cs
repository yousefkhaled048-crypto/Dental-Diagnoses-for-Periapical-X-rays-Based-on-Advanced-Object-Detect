using GraduationProject.Application.Common.Results;
using GraduationProject.Data.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Receptionists.Queries.GetMyShift
{
    public class MyShiftDto
    {
        public string Shift { get; set; }

        public TimeOnly ShiftStart { get; set; }

        public TimeOnly ShiftEnd { get; set; }
    }
    public class GetMyShiftQuery : IRequest<Result<MyShiftDto>>
    {
    }
}
