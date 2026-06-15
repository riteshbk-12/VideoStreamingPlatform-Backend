using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using video.Application.DTO;

namespace video.Application.Interface
{
    public interface IVideoService
    {
        public Task uploadVideo(Stream uploadvideo,string UploadVideoFileName,long totalBytes, Stream thumbnail, string ThumbnailFileName, string title, string description);
        public Task<GetAllVideoDataToController> GetVideoMetadata(int id);

        public Task<SendVideoStreamDTO> GetVideoStream(int id);
        public Task<List<SendVideoMetaDataDTO>> GetVideoMetaDataList();
        public Task<GetSpriteStreamDTO> GetSpriteImageStream(int id);
        public Task<GetVTTStreamDTO> GetVTTFileStream(int id);
    }
}
