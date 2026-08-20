using GraduationProject.Application.Common.Results;
using GraduationProject.Data.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Commands.MarkAttendance
{
    public class MarkAttendanceCommand : IRequest<Result<string>>
    {
        public int SessionId { get; set; }
        public int StudentDoctorId { get; set; }
        [JsonIgnore]
        public AttendanceStatus Status { get; set; }
    }
    public  enum attendancestatus
    {
        Attended=2,
        Absent=3,
        
    }
}