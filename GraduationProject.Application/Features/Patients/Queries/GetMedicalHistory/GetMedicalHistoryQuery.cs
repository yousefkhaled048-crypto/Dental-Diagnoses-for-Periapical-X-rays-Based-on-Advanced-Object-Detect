using GraduationProject.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.GetMedicalHistory
{
    public class GetMedicalHistoryQuery
         : IRequest<Result<List<MedicalHistoryItemDto>>>
    {
    }
    public class MedicalHistoryItemDto
    {
        public int AppointmentId { get; set; }

        public string Title { get; set; }

        public string DoctorName { get; set; }

        public DateOnly Date { get; set; }

        public string Type { get; set; }

        public string Description { get; set; }

        public List<MedicalAttachmentDto> Attachments { get; set; }
            = new();
    }
    public class MedicalAttachmentDto
    {
        public int Id { get; set; }

        public string FileName { get; set; }

        public string FileUrl { get; set; }
    }
}
