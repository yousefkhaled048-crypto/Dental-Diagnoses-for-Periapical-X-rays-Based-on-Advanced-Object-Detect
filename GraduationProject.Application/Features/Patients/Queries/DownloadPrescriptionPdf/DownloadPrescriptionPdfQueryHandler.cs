//using GraduationProject.Application.Contracts.Identity;
//using GraduationProject.Application.Contracts.Repositories;
//using MediatR;
//using Microsoft.EntityFrameworkCore;
//using QuestPDF.Fluent;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace GraduationProject.Application.Features.Patients.Queries.DownloadPrescriptionPdf
//{
//    public class DownloadPrescriptionPdfHandler
//       : IRequestHandler<DownloadPrescriptionPdfQuery, byte[]>
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly ICurrentUserService _currentUser;

//        public DownloadPrescriptionPdfHandler(
//            IUnitOfWork unitOfWork,
//            ICurrentUserService currentUser)
//        {
//            _unitOfWork = unitOfWork;
//            _currentUser = currentUser;
//        }

//        public async Task<byte[]> Handle(
//            DownloadPrescriptionPdfQuery request,
//            CancellationToken cancellationToken)
//        {
//            // 1. Auth check
//            if (!_currentUser.IsAuthenticated)
//                throw new Exception("User is not authenticated");

//            var userId = _currentUser.UserId;

//            if (string.IsNullOrEmpty(userId))
//                throw new Exception("Invalid user context");

//            // 2. Get prescription
//            var prescription = await _unitOfWork.Prescriptions.Query()
//                .AsNoTracking()
//                .Include(p => p.Patient)
//                    .ThenInclude(p => p.User)
//                .Include(p => p.Doctor)
//                    .ThenInclude(d => d.User)
//                .Include(p => p.Items)
//                .FirstOrDefaultAsync(p => p.Id == request.PrescriptionId, cancellationToken);

//            if (prescription == null)
//                throw new Exception("Prescription not found");

//            // 3. Authorization (Patient can only see his prescriptions)
//            if (_currentUser.IsInRole("Patient") &&
//                prescription.Patient.UserId != userId)
//            {
//                throw new Exception("Unauthorized access");
//            }

//            // 4. Generate PDF
//            var pdf = Document.Create(container =>
//            {
//                container.Page(page =>
//                {
//                    page.Margin(30);

//                    page.Header()
//                        .Text("Medical Prescription")
//                        .FontSize(24)
//                        .Bold();

//                    page.Content().Column(col =>
//                    {
//                        col.Spacing(10);

//                        col.Item().Text($"Patient: {prescription.Patient.User.FullName}");
//                        col.Item().Text($"Doctor: {prescription.Doctor.User.FullName}");
//                        col.Item().Text($"Date: {prescription.Date:yyyy-MM-dd}");

//                        col.Item().PaddingTop(15)
//                            .Text("Diagnosis")
//                            .Bold();

//                        col.Item().Text(prescription.Diagnosis);

//                        col.Item().PaddingTop(20)
//                            .Text("Medications")
//                            .FontSize(18)
//                            .Bold();

//                        foreach (var med in prescription.Items)
//                        {
//                            col.Item()
//                                .Border(1)
//                                .Padding(10)
//                                .Column(m =>
//                                {
//                                    m.Item().Text(med.MedicationName).Bold();
//                                    m.Item().Text($"{med.Dosage} - {med.Frequency}");
//                                    m.Item().Text($"Duration: {med.DurationInDays} days");
//                                });
//                        }

//                        if (!string.IsNullOrWhiteSpace(prescription.Notes))
//                        {
//                            col.Item()
//                                .PaddingTop(20)
//                                .Text($"Notes: {prescription.Notes}");
//                        }
//                    });

//                    page.Footer()
//                        .AlignCenter()
//                        .Text("Graduation Project Medical System");
//                });
//            }).GeneratePdf();

//            return pdf;
//        }
//    }
//}
