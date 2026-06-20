using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using video.Application.DTO;
using video.Application.Interface;
using Xabe.FFmpeg;

namespace video.Application.Services
{
    public class MediaProcessingService : IMediaProcessingService
    {
        private readonly IMediaStorageService _mediaStorageService;
        public MediaProcessingService(IMediaStorageService mediaStorageServer)
        {
            _mediaStorageService = mediaStorageServer;
        }
        public async Task<SpriteResultDTO> GenerateSpriteAsync(string videoPath, string videoDirectory, double? duration)
        {
            var spriteDirectory = Path.Combine(videoDirectory, "Sprite");
            if (!Directory.Exists(spriteDirectory)) Directory.CreateDirectory(spriteDirectory);
            string spriteFileName = $"{Guid.NewGuid()}.jpg";
            string OutputPath = Path.Combine(spriteDirectory, spriteFileName );
            string command = $"-i \"{videoPath}\" -vf \"fps=1/15,scale=160:90,tile=10x10\" \"{OutputPath}\"";
            await ExecuteFFMPEGCommand(command);
            return new SpriteResultDTO()
            {
                SpriteFileName = spriteFileName,
                SpriteFilePath = OutputPath
            };
        }

        public async Task<string> GenerateVttAsync(string videoPath, string videoDirectory, double duration, string spriteFileName)
        {
            int interval = 15;
            int thumb_height = 90;
            int thumbWidth = 160;
            int column = 10;
            // Create only the folder

            string OutputPath = Path.Combine(videoDirectory, $"{Guid.NewGuid()}.vtt");
            int totalThumbs = (int)Math.Ceiling(duration / interval);
            StringBuilder vtt = new StringBuilder();
            vtt.AppendLine("WEB_VTT");
            vtt.AppendLine();
            for(int i = 0; i < totalThumbs; i++)
            {
                int start = i * interval;
                int end = (i + 1) * interval;
                int x = (i % column) * thumb_height;
                int y = (i / column) * thumbWidth;
                string startTime = TimeSpan.FromSeconds(start).ToString(@"hh\:mm\:ss\.fff");
                string endTime = TimeSpan.FromSeconds(end).ToString(@"hh\:mm\:ss\.fff");
                vtt.AppendLine($"{startTime} --> {endTime}");
                vtt.AppendLine(
                    $"{spriteFileName}#xywh={x},{y},{thumbWidth},{thumb_height}"
                    );
                vtt.AppendLine();

            }
            await _mediaStorageService.StoreVTTFile(OutputPath, vtt.ToString());
            return OutputPath;

        }

        public async Task<TimeSpan> GetVideoDuration(string path)
        {
            var duration = TimeSpan.Zero;

            try
            {
                var mediainfo = await FFmpeg.GetMediaInfo(path);
                return duration = mediainfo.Duration;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Metadata Error: {ex.Message}");
                return TimeSpan.Zero;

            }
        }
        private async Task ExecuteFFMPEGCommand(string command)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo()
            {
                FileName = "ffmpeg",
                Arguments = command,
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow =true
            };
            using Process process = new Process();
            process.StartInfo=startInfo;
            process.Start();
            
            string error = await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();
            
            Console.WriteLine(error);
            if (process.ExitCode != 0)
            {
                Console.WriteLine($"ffmpeg failed {error}");
            }

        }
        
    }
}
