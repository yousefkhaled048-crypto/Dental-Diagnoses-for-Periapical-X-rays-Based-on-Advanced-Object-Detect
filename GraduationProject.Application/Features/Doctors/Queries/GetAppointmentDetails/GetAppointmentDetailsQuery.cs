using GraduationProject.Application.Common.Results;
using MediatR;

public class GetDoctorAppointmentDetailsQuery
       : IRequest<Result<AppointmentDetailsDto>>
{
    public int AppointmentId { get; set; }
}
public class AppointmentDetailsDto
{
    public int AppointmentId { get; set; }

    public int PatientId { get; set; }

    public string PatientName { get; set; }

    public string? PatientImage { get; set; }

    public string Gender { get; set; }

    public int Age { get; set; }

    public string? Address { get; set; }

    public string AppointmentStatus { get; set; }

    public string AppointmentType { get; set; }

    public string BookingType { get; set; }

    public string PaymentMethod { get; set; }

    public string PaymentStatus { get; set; }

    public DateOnly Date { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public string? Reason { get; set; }

    public string? Notes { get; set; }

    public object? StatusDetails { get; set; }
}

public class CheckInAppointmentDetailsDto
{
    public bool IsCheckedIn { get; set; }

    public TimeOnly? ArrivedAt { get; set; }
}

public class CompletedAppointmentDetailsDto
{
    public bool IsCheckedIn { get; set; }

    public TimeOnly? ArrivedAt { get; set; }

    public int? QueueNumber { get; set; }

    
}

public class CancelledAppointmentDetailsDto
{
    public string? CancellationReason { get; set; }
}

public class RescheduledAppointmentDetailsDto
{
    public string? RescheduleReason { get; set; }
}