using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Features.Appointments.Dtos;
using GraduationProject.Data.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.commands.BookAppointment
{
    public class BookAppointmentCommand : IRequest<Result<AddAppointmentResponseDto>>
    {
        public int DoctorId { get; set; }
        public int ScheduleSlotId { get; set; }
        public string? Notes { get; set; }

        [JsonIgnore]
        public AppointmentType? appointmentType { get; set; }
        [JsonIgnore]
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;


    }
}
