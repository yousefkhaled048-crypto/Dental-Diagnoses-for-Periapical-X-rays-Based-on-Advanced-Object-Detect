using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Features.StudentDoctors.Dtos;
using GraduationProject.Data.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.StudentDoctors.Queries.GetDashboardCard
{

    public class GetDashboardCardQueryHandler
        : IRequestHandler<GetDashboardCardQuery, Result<DashboardCardDto>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public GetDashboardCardQueryHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<DashboardCardDto>> Handle(
            GetDashboardCardQuery request,
            CancellationToken cancellationToken)
        {
            
            if (!currentUserService.IsAuthenticated)
            {
                return Result<DashboardCardDto>.Failure(
                    ResultStatus.Unauthorized,
                    "User is not authenticated");
            }

            var userId = currentUserService.UserId;


            var studentDoctor =
                await unitOfWork.StudentDoctors.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == userId,
                    cancellationToken);

            if (studentDoctor is null)
            {
                return Result<DashboardCardDto>.Failure(
                    ResultStatus.NotFound,
                    "Student doctor not found");
            }

           

            var assignmentsQuery =
                unitOfWork.TrainingSessionAssignments.Query()
                .Include(x => x.TrainingSession)
                .Where(x =>
                    x.StudentDoctorId ==
                    studentDoctor.StudentDoctorId);

          
            var totalSessions =
                await assignmentsQuery.CountAsync(cancellationToken);

           
            var completedSessions =
                await assignmentsQuery.CountAsync(
                    x => x.TrainingSession.Status ==
                         TrainingSessionStatus.Completed
                         && x.AttendanceStatus == AttendanceStatus.Attended,
                    cancellationToken);

          
            var activeSessions =
                await assignmentsQuery.CountAsync(
                    x => x.TrainingSession.Status ==
                         TrainingSessionStatus.InProgress,
                    cancellationToken);

          
            var attendedCount =
                await assignmentsQuery.CountAsync(
                    x => x.AttendanceStatus ==
                         AttendanceStatus.Attended,
                    cancellationToken);

            var absentCount =
                await assignmentsQuery.CountAsync(
                    x => x.AttendanceStatus ==
                         AttendanceStatus.Absent,
                    cancellationToken);

           

           
            double attendanceRate = 0;

            if (totalSessions > 0)
            {
                attendanceRate =
                    (double)attendedCount /
                    totalSessions * 100;
            }

         
            double completionRate = 0;

            if (totalSessions > 0)
            {
                completionRate =
                    (double)attendedCount /
                    totalSessions * 100;
            }

       
            var averageScore =
                await assignmentsQuery
                .Where(x => x.EvaluationScore.HasValue)
                .AverageAsync(
                    x => (double?)x.EvaluationScore,
                    cancellationToken) ?? 0;

            var patients =
                await unitOfWork.PatientCaseAssignments.Query()
                .CountAsync(
                    x => x.StudentDoctorId ==
                         studentDoctor.StudentDoctorId,
                    cancellationToken);

          
            var scans =
                await unitOfWork.CaseStudyViews.Query()
                .CountAsync(
                    x => x.StudentDoctorId ==
                         studentDoctor.StudentDoctorId,
                    cancellationToken);

        
            var medicalRecordsQuery =
                unitOfWork.MedicalRecords.Query()
                .Where(x =>
                    x.StudentDoctorId ==
                    studentDoctor.StudentDoctorId);

            var pendingMedicalRecords =
                await medicalRecordsQuery.CountAsync(
                    x => x.Status ==
                         MedicalRecordStatus.PendingReview,
                    cancellationToken);

            var approvedMedicalRecords =
                await medicalRecordsQuery.CountAsync(
                    x => x.Status ==
                         MedicalRecordStatus.Approved,
                    cancellationToken);

            var rejectedMedicalRecords =
                await medicalRecordsQuery.CountAsync(
                    x => x.Status ==
                         MedicalRecordStatus.Rejected,
                    cancellationToken);

          

            var dto = new DashboardCardDto
            {
              
                Observations = totalSessions,

                Patients = patients,

                Scans = scans,

                CompletionRate =
                    Math.Round(completionRate, 2),

               
                TotalSessions = totalSessions,

                CompletedSessions = completedSessions,

                ActiveSessions = activeSessions,

                AttendanceRate =
                    Math.Round(attendanceRate, 2),

                AverageScore =
                    Math.Round(averageScore, 2),

               
                AttendedSessions = attendedCount,

                AbsentSessions = absentCount,

               

                
                PendingMedicalRecords =
                    pendingMedicalRecords,

                ApprovedMedicalRecords =
                    approvedMedicalRecords,

                RejectedMedicalRecords =
                    rejectedMedicalRecords
            };

            return Result<DashboardCardDto>
                .Success(dto);
        }
    }
}
