using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Patients.Queries.DownloadPrescriptionPdf
{
    public class DownloadPrescriptionPdfQuery : IRequest<byte[]>
    {
        public int PrescriptionId { get; set; }
    }
}
