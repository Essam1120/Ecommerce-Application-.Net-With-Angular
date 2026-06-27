using Ecom.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Infrastructure.Repositories.Services
{
    public class ImageManagmentService : IImageManagmentService
    {
        private readonly IFileProvider fileProvider;
        public ImageManagmentService(IFileProvider fileProvider)
        {
            this.fileProvider = fileProvider;
        }

        public async Task<List<string>> AddImageAsync(IFormFileCollection files, string src)
        {
            List<string> SaveImageSrc = new List<string>();

            string ImageDirectory = Path.Combine(Directory.GetCurrentDirectory(),
                                             "wwwroot",
                                             "Images",
                                             src);

            if (!Directory.Exists(ImageDirectory))
                Directory.CreateDirectory(ImageDirectory);

            foreach (var file in files)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);

                string filePath = Path.Combine(ImageDirectory, fileName);
                string imageSrc= $"/Images/{src}/{fileName}";

                using (FileStream stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                SaveImageSrc.Add(imageSrc);
            }
            return SaveImageSrc;

   
            

        }

        public void DeleteImageAsync(string src)
        {
            var info = fileProvider.GetFileInfo(src);

            if (info.Exists && File.Exists(info.PhysicalPath))
            {
                File.Delete(info.PhysicalPath);
            }

        }
    }
}
