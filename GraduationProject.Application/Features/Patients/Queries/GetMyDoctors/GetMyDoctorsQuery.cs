using GraduationProject.Application.Common.PaginatedResults;
using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Features.Patients.Dtos;
using GraduationProject.Application.Features.Patients.Queries.GetFeedbacks;
using GraduationProject.Application.Features.Prescriptions.Dtos;
using GraduationProject.Application.Features.StudentDoctors.Queries.GetAllMyPrescriptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetMyDoctors
{
    public class GetMyDoctorsQuery
      : IRequest<Result<PaginatedResult<MyDoctorDto>>>
    {
        public string? Search { get; set; }

        public int? SpecializationId { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }

    public class MyDoctorDto
    {
        public int DoctorId { get; set; }
        public int AppointmentId { get; set; }
        public string Name { get; set; } = default!;
        public string? ImageUrl { get; set; }

        public string Specialization { get; set; } = default!;
        public double Rating { get; set; }
        public int ExperienceYears { get; set; }

        public string ClinicName { get; set; } = default!;
        public string? ClinicEmail { get; set; }
        public string? ClinicWebsite { get; set; }
        public string? ClinicHours { get; set; }
        public List<string>? Governments { get; set; }
        public string? ClinicPhoneNumber { get; set; }

        public DateOnly LastAppointmentDate { get; set; }

       
        public List<PrescriptionDtoo> Prescriptions { get; set; } = new();
        public List<FeedbackDto> Feedbacks { get; set; } = new();
    }
    public class PrescriptionDtoo
    {
        public int Id { get; set; }
      
        public string Diagnosis { get; set; } = default!;
        public string Notes { get; set; } = default!;
        public DateTime Date { get; set; }

        public List<PrescriptionItemDto> Items { get; set; } = new();
    }
    public class PrescriptionItemDto
    {
        public string MedicationName { get; set; } = default!;
        public string Dosage { get; set; } = default!;
        public string Frequency { get; set; } = default!;
        public int DurationInDays { get; set; }
    }
    public class FeedbackDto
    {
        public int FeedbackId { get; set; }
    
        public int Rating { get; set; }
        public string Comment { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
    }
}


