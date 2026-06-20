using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using video.Application.Interface;
using TagLib;
using video.Application.DTO;
using Xabe.FFmpeg;
using Xabe.FFmpeg.Events;

namespace video.Application.Services
{
    public class VideoService : IVideoService
    {
        private readonly IVideoRepo _repo;
        private readonly IMediaStorageService _storage;
        private readonly IMediaProcessingService _mediaProcessing;
        private readonly ISpriteDataRepo _spriteDataRepo;
        public VideoService(IVideoRepo repo, IMediaStorageService storage, IMediaProcessingService mediaProcessing, ISpriteDataRepo spriteDataRepo)
        {
            _repo = repo;
            _storage = storage;
            _mediaProcessing = mediaProcessing;
            _spriteDataRepo = spriteDataRepo;
        }

        public async Task<GetSpriteStreamDTO> GetSpriteImageStream(int id)
        {
            var videodata = await _repo.SendVideoMetaData(id);
            if (videodata == null) {
                return null;

            }
            var spritefilepath = "";
            foreach(var spritedata in videodata.GetSpriteDatas)
            {
                 spritefilepath = Path.Combine(Directory.GetCurrentDirectory(), spritedata.SpriteFilePath);

            }
            Stream spriteFile = new FileStream(spritefilepath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return new GetSpriteStreamDTO()
            {
                SpriteFile = spriteFile,
                FileType = "image/jpeg"
            };

        }

        public async Task<GetAllVideoDataToController> GetVideoMetadata(int id)
        {
            var data=await _repo.SendVideoMetaData(id);
            

            return data;
        }

        public async Task<List<SendVideoMetaDataDTO>> GetVideoMetaDataList()
        {
            var data =await _repo.GetListOfVideoMetaData();
            return data;

        }

        public async Task<SendVideoStreamDTO> GetVideoStream(int id)
        {
            var videodata = await _repo.SendVideoMetaData(id);
            if (videodata == null)
            {
                return null;
            }
            var videoPath = Path.Combine(Directory.GetCurrentDirectory(), videodata.Video_URL);
            var stream = new FileStream(videoPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return new SendVideoStreamDTO() {Stream=stream };
        }

        public async Task<GetVTTStreamDTO> GetVTTFileStream(int id)
        {
            var videodata = await _repo.SendVideoMetaData(id);
            if (videodata == null)
            {
                return null;
            }
            var vttfilepath = Path.Combine(Directory.GetCurrentDirectory(), videodata.PreviewVTTPath);
            var stream = new FileStream(vttfilepath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return new GetVTTStreamDTO()
            {
                VTTFile = stream,
                FileType = "text/vtt"
            };
        }

        public async Task uploadVideo(Stream uploadvideo, string UploadVideoFileName, long totalBytes, Stream thumbnail, string ThumbnailFileName, string title, string description)
        {
            var safeTitle = String.Join("_", title.Split(Path.GetInvalidFileNameChars()));
            var videoDirectory = Path.Combine("Videos",$"{Guid.NewGuid()}_{safeTitle}");

            if (!Directory.Exists(videoDirectory))
            {
                Directory.CreateDirectory(videoDirectory);
            }
            var duration = TimeSpan.Zero;
            var imagepath = Path.Combine(videoDirectory, $"{Guid.NewGuid()}_{ThumbnailFileName}");

            await _storage.StoreThumbnailFile(imagepath,thumbnail);

            var path = Path.Combine(videoDirectory, $"{Guid.NewGuid()}_{UploadVideoFileName}");
            await _storage.StoreVideoFile(uploadvideo, path, totalBytes);
            duration=await _mediaProcessing.GetVideoDuration(path);
            var SpriteDTO=await _mediaProcessing.GenerateSpriteAsync(path, videoDirectory, duration.TotalSeconds);
            var PreviewVTTPath=await _mediaProcessing.GenerateVttAsync(path, videoDirectory, duration.TotalSeconds, SpriteDTO.SpriteFileName);

            
            
            var videodata = new AddVideoIntoDatabase
            {
                Title = title,
                Description = description,
                Video_URL = path,
                Thumbnail_url = imagepath,
                Duration = duration.TotalSeconds,
                PreviewVTTPath=PreviewVTTPath,
                Created_AT = DateTime.UtcNow,
                Created_By = 1

            };
            var updatedvideodata=await _repo.SaveVideo(videodata);
            var spritedata = new PostSpritedataDTO
            {
                SpriteFilePath = SpriteDTO.SpriteFilePath,
                SequenceNumber = 1,
                VideoId = updatedvideodata.Id,
                Created_AT = updatedvideodata.Created_AT,
                Created_By = updatedvideodata.Created_By,
            };
            await _spriteDataRepo.PostSpritedata(spritedata);

        }
    }


}
