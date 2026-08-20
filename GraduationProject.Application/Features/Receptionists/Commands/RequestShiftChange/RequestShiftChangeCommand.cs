using GraduationProject.Application.Common.Results;
using GraduationProject.Data.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Receptionists.Commands.RequestShiftChange
{
    public class RequestShiftChangeCommand : IRequest<Result<string>>
    {
        [JsonIgnore]
        public ShiftType RequestedShift { get; set; }

        public TimeOnly RequestedStart { get; set; }

        public TimeOnly RequestedEnd { get; set; }
    }
}
