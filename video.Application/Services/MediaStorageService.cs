using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using video.Application.Interface;

namespace video.Application.Services
{
    public class MediaStorageService : IMediaStorageService
    {
        public async Task StoreThumbnailFile(string imagepath,Stream thumbnail)
        {
            using (var ImageOutput = new FileStream(imagepath, FileMode.Create))
            {
                await thumbnail.CopyToAsync(ImageOutput);
            }
        }

        public async Task StoreVideoFile(Stream uploadvideo, string videopath, long totalBytes)
        {
            byte[] buffer = new byte[81920]; // 80KB chunks
            long totalRead = 0;
            int read;

            using (var output = new FileStream(videopath, FileMode.Create))
            {
                while ((read = await uploadvideo.ReadAsync(buffer, 0, buffer.Length)) > 0)
                {
                    await output.WriteAsync(buffer, 0, read);
                    totalRead += read;

                    // Calculate progress
                    double progress = (double)totalRead / totalBytes * 100;

                    // Log it or send to a Progress Hub (SignalR)
                    Console.WriteLine($"Uploaded: {progress:0.00}%");
                }
                await output.FlushAsync();
            }
        }

        public async Task StoreVTTFile(string FilePath, string VttFileContent)
        {
            await File.WriteAllTextAsync(FilePath, VttFileContent);
        }
    }
}
