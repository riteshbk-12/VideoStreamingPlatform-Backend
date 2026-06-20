using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using video.Application.DTO;

namespace video.Application.Interface
{
    public interface IMediaProcessingService
    {
        Task<TimeSpan> GetVideoDuration(string path);
        Task<SpriteResultDTO> GenerateSpriteAsync(string videoPath, string videoDirectory, double? duration);
        Task<string> GenerateVttAsync(string videoPath, string videoDirectory, double duration, string spriteFileName);
    }
}
