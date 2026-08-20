using GraduationProject.Application.Common.Results;
using GraduationProject.Data.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.BulkMarkAttendance
{
    public class BulkMarkAttendanceCommand : IRequest<Result<string>>
    {
        public int SessionId { get; set; }

        public List<StudentAttendanceDto> Students { get; set; } = new();
    }

    public class StudentAttendanceDto
    {
        public int StudentDoctorId { get; set; }

        public AttendanceStatus Status { get; set; }
    }
   
}
