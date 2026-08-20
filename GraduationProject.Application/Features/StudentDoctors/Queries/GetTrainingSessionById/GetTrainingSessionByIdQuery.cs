using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetTrainingSessionById
{
    public class GetTrainingSessionByIdQuery
      : IRequest<Result<TrainingSessionDetailsDto>>
    {
        public int Id { get; set; }

        public GetTrainingSessionByIdQuery(int id)
        {
            Id = id;
        }
    }

    public class TrainingSessionDetailsDto
    {
        public int Id { get; set; }

        public DateOnly Date { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public string? Topic { get; set; }

        public string? Notes { get; set; }

        public string Status { get; set; }

        public List<AssignedStudentDto> AssignedStudents { get; set; }
            = new();
    }

    public class AssignedStudentDto
    {
        public int StudentDoctorId { get; set; }

        public string StudentName { get; set; }

        public string University { get; set; }

        public int YearsOfStudy { get; set; }

        public string Attendance { get; set; }

        public int? Score { get; set; }
    }
}
