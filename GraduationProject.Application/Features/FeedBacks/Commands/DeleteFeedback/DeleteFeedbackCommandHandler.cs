using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.FeedBacks.Commands.DeleteFeedback
{
    public class DeleteFeedbackCommandHandler
    : IRequestHandler<DeleteFeedbackCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;

        public DeleteFeedbackCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
        }

        public async Task<Result<string>> Handle(
            DeleteFeedbackCommand request,
            CancellationToken cancellationToken)
        {
            if (!currentUserService.IsAuthenticated)
                return Result<string>.Failure(
                    ResultStatus.Unauthorized,
                    "Unauthorized access");

            var patient = await unitOfWork.Patients.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == currentUserService.UserId,
                    cancellationToken);

            if (patient is null)
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Patient not found");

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
                    "Not your appointment");

            var feedback = await unitOfWork.Feedbacks.Query()
                .FirstOrDefaultAsync(
                    x => x.AppointmentId == request.AppointmentId,
                    cancellationToken);

            if (feedback is null)
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Feedback not found");

            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(
                    x => x.DoctorId == appointment.DoctorId,
                    cancellationToken);

            if (doctor is null)
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");

          appointment.IsFeedbackGiven = false;
            var oldRating = feedback.Rating;

            if (doctor.RatingCount <= 1)
            {
                doctor.Rating = 0;
                doctor.RatingCount = 0;
            }
            else
            {
                doctor.Rating =
                    ((doctor.Rating * doctor.RatingCount) - oldRating)
                    / (doctor.RatingCount - 1);

                doctor.RatingCount -= 1;
            }

             unitOfWork.Feedbacks.Delete(feedback);
            await unitOfWork.SaveAsync();

            return Result<string>.Success("Feedback deleted successfully");
        }
    }
}
