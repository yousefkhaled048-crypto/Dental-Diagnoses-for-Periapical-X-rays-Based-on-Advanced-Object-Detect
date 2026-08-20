using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Data.Enums
{
    public enum PatientAppointmentStatus
    {
        Upcoming,
        Completed = 3,
        Cancelled = 4,
        Missed = 5
    }
}

