using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using video.Application.Interface;

namespace video.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoController : ControllerBase
    {
        private readonly IVideoService _VideoService;
        public VideoController(IVideoService videoService)
        {
            _VideoService = videoService;
        }
        [HttpPost]
        [RequestSizeLimit(524288000)]
        [RequestFormLimits(MultipartBodyLengthLimit = 524288000)]
        public async  Task<IActionResult> UploadVideo(IFormFile uploadvideo,IFormFile thumbnail, string title, string description)
        {
            var video = uploadvideo.OpenReadStream();
            var ThumbnailImage = thumbnail.OpenReadStream();
            await _VideoService.uploadVideo(video, uploadvideo.FileName,uploadvideo.Length, ThumbnailImage, thumbnail.FileName, title, description);
            return Ok("video uploaded successfully");
        }

        [HttpGet("GetVideoById/{id}")]
        public async Task<IActionResult> GetVideoById(int id)
        {
            var data= await _VideoService.GetVideoMetadata(id);
            return Ok( data) ;
        }

        [HttpGet("GetVideoStreamedById/{id}")]
        public async Task<IActionResult> GetVideoStreamedById(int id)
        {
            var stream =await _VideoService.GetVideoStream(id);
            return File(stream.Stream,contentType:"video/mp4",enableRangeProcessing:true);
        }
        [HttpGet("GetAllVideoMetaData")]
        public async Task<IActionResult> GetListOfVideoMetaData()
        {
            var data =await _VideoService.GetVideoMetaDataList();
            return Ok(data);
        }
        [HttpGet("GetThumbnailImageUrlById/{id}")]
        public async Task<IActionResult> GetThumbnailImageUrlById(int id)
        {
            var data = await _VideoService.GetVideoMetadata(id);
            var videoFullPath = Path.Combine(Directory.GetCurrentDirectory(), data.Thumbnail_url);
            return PhysicalFile(videoFullPath, "image/jpeg");
        }

        [HttpGet("GetSpriteFileById/{id}")]
        public async Task<IActionResult> GetSpriteFileById(int id)
        {
            var data = await _VideoService.GetSpriteImageStream(id);
            return File(data.SpriteFile, data.FileType);
        }

        [HttpGet("GetVTTFileById/{id}")]
        public async Task<IActionResult> GetVTTFileById(int id)
        {
            var data = await _VideoService.GetVTTFileStream(id);
            return File(data.VTTFile, data.FileType);
        }
    }
}
