using GraduationProject.Application.Common.Results;
using GraduationProject.Application.Contracts.Identity;
using GraduationProject.Application.Contracts.Repositories;
using GraduationProject.Application.Contracts.Services;
using GraduationProject.Data.Enums;
using GraduationProject.Data.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Application.Features.Scans.Commands.CreateScan
{
    public class CreateScanCommandHandler
   : IRequestHandler<CreateScanCommand, Result<string>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IAiService aiService;
        private readonly IFileServices fileServices;
        private readonly ITreatmentAiService treatmentAiService;

        public CreateScanCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IAiService aiService,
            IFileServices fileServices, ITreatmentAiService treatmentAiService)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.aiService = aiService;
            this.fileServices = fileServices;
            this.treatmentAiService = treatmentAiService;
        }

        //    public async Task<Result<string>> Handle(
        //        CreateScanCommand request,
        //        CancellationToken cancellationToken)
        //    {
        //        #region AUTH
        //        if (!currentUserService.IsAuthenticated)
        //            return Result<string>.Failure(ResultStatus.Unauthorized, "Unauthorized");
        //        #endregion

        //        #region DOCTOR
        //        var userId = currentUserService.UserId;

        //        var doctor = await unitOfWork.Doctors.Query()
        //            .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

        //        if (doctor == null)
        //            return Result<string>.Failure(ResultStatus.NotFound, "Doctor not found");
        //        #endregion

        //        #region PATIENT
        //        var patient = await unitOfWork.Patients.Query()
        //            .FirstOrDefaultAsync(x => x.PatientId == request.PatientId, cancellationToken);

        //        if (patient == null)
        //            return Result<string>.Failure(ResultStatus.NotFound, "Patient not found");
        //        #endregion
        //        var uploadResult = await fileServices.UploadImageAsync(request.File);
        //        if(!uploadResult.IsSuccess)
        //            return Result<string>.Failure(ResultStatus.Failure, uploadResult.Message);
        //        #region CREATE SCAN
        //        var scan = new Scan
        //        {
        //            DoctorId = doctor.DoctorId,
        //            PatientId = patient.PatientId,

        //            FileName = request.File.FileName,
        //            FileType = request.File.ContentType,
        //            FileSize = request.File.Length,

        //            ScanType = request.ScanType,
        //            Priority = request.Priority,

        //            Status = ScanStatus.Pending,
        //            AIStatus = AIStatus.Pending,
        //            FileUrl = uploadResult.Error == null ? uploadResult.Value!.FileUrl : null,
        //            UploadedAt = DateTime.Now,
        //            CreatedAt = DateTime.Now
        //        };

        //        await unitOfWork.Scans.AddAsync(scan);
        //        await unitOfWork.SaveAsync();
        //        #endregion

        //        #region CALL AI
        //        try
        //        {
        //            scan.AIStatus = AIStatus.Processing;
        //            await unitOfWork.SaveAsync();

        //            var aiResult = await aiService.PredictAsync(request.File);


        //            var detections = aiResult?.Results?
        //                .SelectMany(r => r.Detections)
        //                .ToList();

        //            Console.WriteLine("===== AI DEBUG =====");
        //            Console.WriteLine($"Results Count: {aiResult?.Results?.Count ?? 0}");
        //            Console.WriteLine($"Detections Count: {detections?.Count ?? 0}");


        //            if (detections != null && detections.Any())
        //            {
        //                var entities = detections.Select(d => new ScanDetection
        //                {
        //                    ScanId = scan.Id,
        //                    ClassName = d.ClassName,
        //                    Confidence = d.Confidence,
        //                    X1 = d.X1,
        //                    Y1 = d.Y1,
        //                    X2 = d.X2,
        //                    Y2 = d.Y2
        //                }).ToList();

        //                await unitOfWork.ScanDetections.AddRangeAsync(entities);
        //            }


        //            var base64 = aiResult?.Results?
        //    .FirstOrDefault()?
        //    .Result_Image_B64;

        //            scan.AnnotatedImageUrl =
        //                await SaveBase64ImageAsync(base64);

        //            scan.AIStatus = AIStatus.Completed;

        //            await unitOfWork.SaveAsync();

        //            return Result<string>.Success(
        //                detections != null && detections.Any()
        //                    ? "Scan processed successfully"
        //                    : "Scan processed (no detections found)");
        //        }
        //        catch (Exception ex)
        //        {
        //            scan.AIStatus = AIStatus.Failed;
        //            await unitOfWork.SaveAsync();

        //            return Result<string>.Failure(
        //                ResultStatus.Failure,
        //                $"AI failed: {ex.Message}");
        //        }
        //        #endregion
        //    }
        private async Task<string> SaveBase64ImageAsync(string base64Image, string folderName = "AI")
        {
            if (string.IsNullOrEmpty(base64Image))
                return null;


            if (base64Image.Contains(","))
                base64Image = base64Image.Split(',')[1];

            var bytes = Convert.FromBase64String(base64Image);

            var fileName = $"{Guid.NewGuid()}.jpg";

            var folderPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "uploads",
                folderName);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fullPath = Path.Combine(folderPath, fileName);

            await File.WriteAllBytesAsync(fullPath, bytes);


            return $"/uploads/{folderName}/{fileName}";
        }


        public async Task<Result<string>> Handle(
        CreateScanCommand request,
        CancellationToken cancellationToken)
        {
            #region AUTH
            if (!currentUserService.IsAuthenticated)
                return Result<string>.Failure(
                    ResultStatus.Unauthorized,
                    "Unauthorized");
            #endregion

            #region DOCTOR
            var userId = currentUserService.UserId;

            var doctor = await unitOfWork.Doctors.Query()
                .FirstOrDefaultAsync(
                    x => x.UserId == userId,
                    cancellationToken);

            if (doctor == null)
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Doctor not found");
            #endregion

            #region PATIENT
            var patient = await unitOfWork.Patients.Query()
                .FirstOrDefaultAsync(
                    x => x.PatientId == request.PatientId,
                    cancellationToken);

            if (patient == null)
                return Result<string>.Failure(
                    ResultStatus.NotFound,
                    "Patient not found");
            #endregion

            var uploadResult =
                await fileServices.UploadImageAsync(request.File);

            if (!uploadResult.IsSuccess)
                return Result<string>.Failure(
                    ResultStatus.Failure,
                    uploadResult.Message);

            #region CREATE SCAN

            var scan = new Scan
            {
                DoctorId = doctor.DoctorId,
                PatientId = patient.PatientId,

                FileName = request.File.FileName,
                FileType = request.File.ContentType,
                FileSize = request.File.Length,

                ScanType = request.ScanType,
                Priority = request.Priority,

                Status = ScanStatus.Pending,
                AIStatus = AIStatus.Pending,

                FileUrl = uploadResult.Value!.FileUrl,

                UploadedAt = DateTime.Now,
                CreatedAt = DateTime.Now
            };

            await unitOfWork.Scans.AddAsync(scan);
            await unitOfWork.SaveAsync();

            #endregion

            #region CALL AI

            try
            {
                scan.AIStatus = AIStatus.Processing;

                await unitOfWork.SaveAsync();

                var aiResult =
                    await aiService.PredictAsync(request.File);

                var detections = aiResult?.Results?
                    .SelectMany(r => r.Detections)
                    .ToList();

                Console.WriteLine("===== AI DEBUG =====");
                Console.WriteLine($"Results Count: {aiResult?.Results?.Count ?? 0}");
                Console.WriteLine($"Detections Count: {detections?.Count ?? 0}");

                if (detections != null && detections.Any())
                {
                    var scanDetections = detections
                        .Select(d => new ScanDetection
                        {
                            ScanId = scan.Id,

                            ClassName = d.ClassName,

                            Confidence = d.Confidence,

                            X1 = d.X1,
                            Y1 = d.Y1,

                            X2 = d.X2,
                            Y2 = d.Y2
                        })
                        .ToList();

                    await unitOfWork
                        .ScanDetections
                        .AddRangeAsync(scanDetections);

                    await unitOfWork.SaveAsync();




                    await unitOfWork.SaveAsync();
                }



                var base64 = aiResult?.Results?
                    .FirstOrDefault()?
                    .Result_Image_B64;

                scan.AnnotatedImageUrl =
                    await SaveBase64ImageAsync(base64);

                scan.AIStatus = AIStatus.Completed;

                await unitOfWork.SaveAsync();

                return Result<string>.Success(
                    detections != null && detections.Any()
                        ? "Scan processed successfully with treatment recommendations"
                        : "Scan processed successfully (no detections found)");
            }
            catch (Exception ex)
            {
                scan.AIStatus = AIStatus.Failed;

                await unitOfWork.SaveAsync();

                return Result<string>.Failure(
                    ResultStatus.Failure,
                    $"AI failed: {ex.Message}");
            }

            #endregion
        }

    }
    //public class CreateScanCommandHandler
    //: IRequestHandler<CreateScanCommand, Result<string>>
    //{
    //    private readonly IUnitOfWork unitOfWork;
    //    private readonly ICurrentUserService currentUserService;
    //    private readonly IAiService aiService;
    //    private readonly IFileServices fileServices;
    //    private readonly ITreatmentAiService treatmentAiService;

    //    public CreateScanCommandHandler(
    //        IUnitOfWork unitOfWork,
    //        ICurrentUserService currentUserService,
    //        IAiService aiService,
    //        IFileServices fileServices,ITreatmentAiService treatmentAiService)
    //    {
    //        this.unitOfWork = unitOfWork;
    //        this.currentUserService = currentUserService;
    //        this.aiService = aiService;
    //        this.fileServices = fileServices;
    //        this.treatmentAiService = treatmentAiService;
    //    }

    //    //    public async Task<Result<string>> Handle(
    //    //        CreateScanCommand request,
    //    //        CancellationToken cancellationToken)
    //    //    {
    //    //        #region AUTH
    //    //        if (!currentUserService.IsAuthenticated)
    //    //            return Result<string>.Failure(ResultStatus.Unauthorized, "Unauthorized");
    //    //        #endregion

    //    //        #region DOCTOR
    //    //        var userId = currentUserService.UserId;

    //    //        var doctor = await unitOfWork.Doctors.Query()
    //    //            .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

    //    //        if (doctor == null)
    //    //            return Result<string>.Failure(ResultStatus.NotFound, "Doctor not found");
    //    //        #endregion

    //    //        #region PATIENT
    //    //        var patient = await unitOfWork.Patients.Query()
    //    //            .FirstOrDefaultAsync(x => x.PatientId == request.PatientId, cancellationToken);

    //    //        if (patient == null)
    //    //            return Result<string>.Failure(ResultStatus.NotFound, "Patient not found");
    //    //        #endregion
    //    //        var uploadResult = await fileServices.UploadImageAsync(request.File);
    //    //        if(!uploadResult.IsSuccess)
    //    //            return Result<string>.Failure(ResultStatus.Failure, uploadResult.Message);
    //    //        #region CREATE SCAN
    //    //        var scan = new Scan
    //    //        {
    //    //            DoctorId = doctor.DoctorId,
    //    //            PatientId = patient.PatientId,

    //    //            FileName = request.File.FileName,
    //    //            FileType = request.File.ContentType,
    //    //            FileSize = request.File.Length,

    //    //            ScanType = request.ScanType,
    //    //            Priority = request.Priority,

    //    //            Status = ScanStatus.Pending,
    //    //            AIStatus = AIStatus.Pending,
    //    //            FileUrl = uploadResult.Error == null ? uploadResult.Value!.FileUrl : null,
    //    //            UploadedAt = DateTime.Now,
    //    //            CreatedAt = DateTime.Now
    //    //        };

    //    //        await unitOfWork.Scans.AddAsync(scan);
    //    //        await unitOfWork.SaveAsync();
    //    //        #endregion

    //    //        #region CALL AI
    //    //        try
    //    //        {
    //    //            scan.AIStatus = AIStatus.Processing;
    //    //            await unitOfWork.SaveAsync();

    //    //            var aiResult = await aiService.PredictAsync(request.File);


    //    //            var detections = aiResult?.Results?
    //    //                .SelectMany(r => r.Detections)
    //    //                .ToList();

    //    //            Console.WriteLine("===== AI DEBUG =====");
    //    //            Console.WriteLine($"Results Count: {aiResult?.Results?.Count ?? 0}");
    //    //            Console.WriteLine($"Detections Count: {detections?.Count ?? 0}");


    //    //            if (detections != null && detections.Any())
    //    //            {
    //    //                var entities = detections.Select(d => new ScanDetection
    //    //                {
    //    //                    ScanId = scan.Id,
    //    //                    ClassName = d.ClassName,
    //    //                    Confidence = d.Confidence,
    //    //                    X1 = d.X1,
    //    //                    Y1 = d.Y1,
    //    //                    X2 = d.X2,
    //    //                    Y2 = d.Y2
    //    //                }).ToList();

    //    //                await unitOfWork.ScanDetections.AddRangeAsync(entities);
    //    //            }


    //    //            var base64 = aiResult?.Results?
    //    //    .FirstOrDefault()?
    //    //    .Result_Image_B64;

    //    //            scan.AnnotatedImageUrl =
    //    //                await SaveBase64ImageAsync(base64);

    //    //            scan.AIStatus = AIStatus.Completed;

    //    //            await unitOfWork.SaveAsync();

    //    //            return Result<string>.Success(
    //    //                detections != null && detections.Any()
    //    //                    ? "Scan processed successfully"
    //    //                    : "Scan processed (no detections found)");
    //    //        }
    //    //        catch (Exception ex)
    //    //        {
    //    //            scan.AIStatus = AIStatus.Failed;
    //    //            await unitOfWork.SaveAsync();

    //    //            return Result<string>.Failure(
    //    //                ResultStatus.Failure,
    //    //                $"AI failed: {ex.Message}");
    //    //        }
    //    //        #endregion
    //    //    }
    //    private async Task<string> SaveBase64ImageAsync(string base64Image, string folderName = "AI")
    //    {
    //        if (string.IsNullOrEmpty(base64Image))
    //            return null;


    //        if (base64Image.Contains(","))
    //            base64Image = base64Image.Split(',')[1];

    //        var bytes = Convert.FromBase64String(base64Image);

    //        var fileName = $"{Guid.NewGuid()}.jpg";

    //        var folderPath = Path.Combine(
    //            Directory.GetCurrentDirectory(),
    //            "wwwroot",
    //            "uploads",
    //            folderName);

    //        if (!Directory.Exists(folderPath))
    //            Directory.CreateDirectory(folderPath);

    //        var fullPath = Path.Combine(folderPath, fileName);

    //        await File.WriteAllBytesAsync(fullPath, bytes);


    //        return $"/uploads/{folderName}/{fileName}";
    //    }


    //    public async Task<Result<string>> Handle(
    //    CreateScanCommand request,
    //    CancellationToken cancellationToken)
    //    {
    //        #region AUTH
    //        if (!currentUserService.IsAuthenticated)
    //            return Result<string>.Failure(
    //                ResultStatus.Unauthorized,
    //                "Unauthorized");
    //        #endregion

    //        #region DOCTOR
    //        var userId = currentUserService.UserId;

    //        var doctor = await unitOfWork.Doctors.Query()
    //            .FirstOrDefaultAsync(
    //                x => x.UserId == userId,
    //                cancellationToken);

    //        if (doctor == null)
    //            return Result<string>.Failure(
    //                ResultStatus.NotFound,
    //                "Doctor not found");
    //        #endregion

    //        #region PATIENT
    //        var patient = await unitOfWork.Patients.Query()
    //            .FirstOrDefaultAsync(
    //                x => x.PatientId == request.PatientId,
    //                cancellationToken);

    //        if (patient == null)
    //            return Result<string>.Failure(
    //                ResultStatus.NotFound,
    //                "Patient not found");
    //        #endregion

    //        var uploadResult =
    //            await fileServices.UploadImageAsync(request.File);

    //        if (!uploadResult.IsSuccess)
    //            return Result<string>.Failure(
    //                ResultStatus.Failure,
    //                uploadResult.Message);

    //        #region CREATE SCAN

    //        var scan = new Scan
    //        {
    //            DoctorId = doctor.DoctorId,
    //            PatientId = patient.PatientId,

    //            FileName = request.File.FileName,
    //            FileType = request.File.ContentType,
    //            FileSize = request.File.Length,

    //            ScanType = request.ScanType,
    //            Priority = request.Priority,

    //            Status = ScanStatus.Pending,
    //            AIStatus = AIStatus.Pending,

    //            FileUrl = uploadResult.Value!.FileUrl,

    //            UploadedAt = DateTime.Now,
    //            CreatedAt = DateTime.Now
    //        };

    //        await unitOfWork.Scans.AddAsync(scan);
    //        await unitOfWork.SaveAsync();

    //        #endregion

    //        #region CALL AI

    //        try
    //        {
    //            scan.AIStatus = AIStatus.Processing;

    //            await unitOfWork.SaveAsync();

    //            var aiResult =
    //                await aiService.PredictAsync(request.File);

    //            var detections = aiResult?.Results?
    //                .SelectMany(r => r.Detections)
    //                .ToList();

    //            Console.WriteLine("===== AI DEBUG =====");
    //            Console.WriteLine($"Results Count: {aiResult?.Results?.Count ?? 0}");
    //            Console.WriteLine($"Detections Count: {detections?.Count ?? 0}");

    //            if (detections != null && detections.Any())
    //            {
    //                var scanDetections = detections
    //                    .Select(d => new ScanDetection
    //                    {
    //                        ScanId = scan.Id,

    //                        ClassName = d.ClassName,

    //                        Confidence = d.Confidence,

    //                        X1 = d.X1,
    //                        Y1 = d.Y1,

    //                        X2 = d.X2,
    //                        Y2 = d.Y2
    //                    })
    //                    .ToList();

    //                await unitOfWork
    //                    .ScanDetections
    //                    .AddRangeAsync(scanDetections);

    //                await unitOfWork.SaveAsync();


    //            //    var treatmentResult =
    //            //        await treatmentAiService
    //            //            .GetRecommendationsAsync(
    //            //                scanDetections);

    //            //    if (treatmentResult?.Recommendations != null
    //            //        && treatmentResult.Recommendations.Any())
    //            //    {
    //            //        var recommendations =
    //            //            treatmentResult.Recommendations
    //            //            .Select(r => new TreatmentRecommendation
    //            //            {
    //            //                ScanId = scan.Id,

    //            //                Finding = r.Finding,

    //            //                Severity = r.Severity,

    //            //                Specialist = r.Specialist,

    //            //                Recommendation = r.Treatment,

    //            //                IsApprovedByDoctor = false,

    //            //                CreatedAt = DateTime.UtcNow
    //            //            })
    //            //            .ToList();

    //            //        await unitOfWork
    //            //            .TreatmentRecommendations
    //            //            .AddRangeAsync(recommendations);

    //            //        await unitOfWork.SaveAsync();
    //            //    }
    //            //}

    //            var base64 = aiResult?.Results?
    //                .FirstOrDefault()?
    //                .Result_Image_B64;

    //            scan.AnnotatedImageUrl =
    //                await SaveBase64ImageAsync(base64);

    //            scan.AIStatus = AIStatus.Completed;

    //            await unitOfWork.SaveAsync();

    //            return Result<string>.Success(
    //                detections != null && detections.Any()
    //                    ? "Scan processed successfully with treatment recommendations"
    //                    : "Scan processed successfully (no detections found)");
    //        }
    //        catch (Exception ex)
    //        {
    //            scan.AIStatus = AIStatus.Failed;

    //            await unitOfWork.SaveAsync();

    //            return Result<string>.Failure(
    //                ResultStatus.Failure,
    //                $"AI failed: {ex.Message}");
    //        }

    //        #endregion
    //    }

    //}
}
