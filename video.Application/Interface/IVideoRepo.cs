using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using video.Application.DTO;
using video.Domain.Model;

namespace video.Application.Interface
{
    public interface IVideoRepo
    {
        
        public Task<VideoStore> SaveVideo(AddVideoIntoDatabase dto );
        public Task<GetAllVideoDataToController> SendVideoMetaData(int id);
        public Task<List<SendVideoMetaDataDTO>> GetListOfVideoMetaData();
    }
}
