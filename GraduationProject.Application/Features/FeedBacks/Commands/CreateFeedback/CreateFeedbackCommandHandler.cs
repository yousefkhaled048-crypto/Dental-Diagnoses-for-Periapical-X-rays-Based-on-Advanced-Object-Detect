using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Application.Features.Doctors.Dtos;
using GraduationProject.Data.Enums;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.FeedBacks.Commands.CreateFeedback
{
    public class CreateFeedbackCommandHandler
     : IRequestHandler<CreateFeedbackCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly INotificationService notificationService;

        public CreateFeedbackCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            INotificationService notificationService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.notificationService = notificationService;
        }

        public async Task<Result<string>> Handle(
            CreateFeedbackCommand request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
                return Result<string>.Failure(
                    ResultStatus.Unauthorized,
                    "Unauthorized access. Please log in");

            var patient = await unitOfWork.Patients.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == currentUserService.UserId,
                    cancellationToken);

            if (patient is null)
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Patient profile not found");

            var appointment = await unitOfWork.Appointments.Query()
                .FirstOrDefaultAsync(
                    x => x.AppointmentId == request.AppointmentId,
                    cancellationToken);

            if (appointment is null)
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Appointment not found");

            if (appointment.PatientId != patient.PatientId)
                return Result<string>.Failure(
                    ResultStatus.Forbidden,
                    "You cannot review this appointment");

            if (appointment.AppointmentStatus != AppointmentStatus.Completed)
                return Result<string>.Failure(
                    ResultStatus.Forbidden,
                    "Feedback can only be submitted for completed appointments");

            var feedbackExists = await unitOfWork.Feedbacks.Query()
                .AnyAsync(
                    x => x.AppointmentId == request.AppointmentId,
                    cancellationToken);

            if (feedbackExists)
                return Result<string>.Failure(
                    ResultStatus.Conflict,
                    "Feedback already submitted for this appointment");

            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(
                    x => x.DoctorId == appointment.DoctorId,
                    cancellationToken);

            if (doctor is null)
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            appointment.IsFeedbackGiven = true;
            var feedback = new Feedback
            {
                AppointmentId = appointment.AppointmentId,
                DoctorId = appointment.DoctorId,
                PatientId = patient.PatientId,
                Rating = request.Rating,
                Comment = request.Comment,
                CreatedAt = DateTime.Now,
               
            };

            var newRatingCount = doctor.RatingCount + 1;

            doctor.Rating =
                ((doctor.Rating * doctor.RatingCount) + request.Rating)
                / newRatingCount;

            doctor.RatingCount = newRatingCount;

            await unitOfWork.Feedbacks.AddAsync(feedback);
            await unitOfWork.SaveAsync();
            await notificationService.SendToUserAsync(
    doctor.UserId,
    "New Feedback Received",
    $"You received a new rating of {request.Rating}⭐ with comment: \"{request.Comment}\"",
    NotificationType.Success
);

            return Result<string>.Success(
                "Feedback submitted successfully");
        }
    }
}
