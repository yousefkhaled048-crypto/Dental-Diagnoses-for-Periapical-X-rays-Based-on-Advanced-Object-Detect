using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraduationProject.Infrastructure.Helpers
{
    public static class AIHelper
    {
        public static async Task<string>
            SaveBase64ImageAsync(
                string base64,
                string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var fileName =
                $"{Guid.NewGuid()}.png";

            var fullPath =
                Path.Combine(folderPath, fileName);

            var imageBytes =
                Convert.FromBase64String(base64);

            await File.WriteAllBytesAsync(
                fullPath,
                imageBytes);

            return fileName;
        }
    }
}
