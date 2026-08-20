//using GraduationProject.Application.Contracts.Services;
//using GraduationProject.Infrastructure.Helpers;
//using GraduationProject.Infrastructure.Services;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace GraduationProject.Api.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AiController : ControllerBase
//    {
//        private readonly ITreatmentService _treatmentService;

//        public AiController(
//            ITreatmentService treatmentService)
//        {
//            _treatmentService = treatmentService;
//        }

//        [HttpGet("treatment")]
//        public async Task<IActionResult> TestTreatment()
//        {
//            var result =
//                await _treatmentService.TestTreatmentAsync();

//            return Ok(result);
//        }
//        //    private readonly IAiService aiService;
//        //    public AiController(IAiService aiService)
//        //    {
//        //        this.aiService = aiService;
//        //    }
//        //    [HttpPost("test")]
//        //    public async Task<IActionResult> Test(IFormFile image)
//        //    {
//        //        // wwwroot/Uploads/Scans
//        //        var scansFolder = Path.Combine(
//        //            Directory.GetCurrentDirectory(),
//        //            "wwwroot",
//        //            "Uploads",
//        //            "Scans");

//        //        // create folder if not exists
//        //        if (!Directory.Exists(scansFolder))
//        //        {
//        //            Directory.CreateDirectory(scansFolder);
//        //        }

//        //        // unique image name
//        //        var imageName =
//        //            $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";

//        //        // full image path
//        //        var imagePath =
//        //            Path.Combine(scansFolder, imageName);

//        //        // save original image
//        //        using (var stream = new FileStream(
//        //                   imagePath,
//        //                   FileMode.Create))
//        //        {
//        //            await image.CopyToAsync(stream);
//        //        }

//        //        // call AI model
//        //        var result =
//        //            await aiService.PredictAsync(imagePath);

//        //        var firstResult = result.Results.FirstOrDefault();

//        //        if (firstResult == null)
//        //        {
//        //            return BadRequest("AI returned no results.");
//        //        }

//        //        // wwwroot/Uploads/AI
//        //        var aiFolder = Path.Combine(
//        //            Directory.GetCurrentDirectory(),
//        //            "wwwroot",
//        //            "Uploads",
//        //            "AI");

//        //        // save annotated image from base64
//        //        var annotatedImageName =
//        //            await AIHelper.SaveBase64ImageAsync(
//        //                firstResult.Result_Image_B64,
//        //                aiFolder);

//        //        // image url
//        //        var annotatedImageUrl =
//        //            $"{Request.Scheme}://{Request.Host}/Uploads/AI/{annotatedImageName}";

//        //        return Ok(new
//        //        {
//        //            Detections = firstResult.Detections,
//        //            AnnotatedImage = annotatedImageUrl
//        //        });
//        //    }
//        //}
//    }

//}