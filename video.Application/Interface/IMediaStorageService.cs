using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace video.Application.Interface
{
    public interface IMediaStorageService
    {
        public Task StoreVideoFile(Stream uploadvideo, string videoPath, long totalBytes);
        public Task StoreThumbnailFile(string imagePath,Stream thumbnail);
        public Task StoreVTTFile(string FilePath, string VttFileContent);
    }
}
