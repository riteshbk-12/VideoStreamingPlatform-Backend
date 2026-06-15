using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using video.Application.DTO;
using video.Application.Interface;
using video.Application.mapper;
using video.Domain.Model;
using video.Infrastructure.Data;

namespace video.Infrastructure.Repo
{
    public class VideoRepo : IVideoRepo
    {
        private readonly ApplicationDBContext _context;
        private readonly IMapper _mapper;
        public VideoRepo(ApplicationDBContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<SendVideoMetaDataDTO>> GetListOfVideoMetaData()
        {
            var list = await _context.VideoStores.ToListAsync();
            var mappedlist = _mapper.Map<List<SendVideoMetaDataDTO>>(list);
            return mappedlist;
        }

        public async Task<VideoStore> SaveVideo(AddVideoIntoDatabase dto)
        {
            var videodata = _mapper.Map<VideoStore>(dto);
            await _context.VideoStores.AddAsync(videodata);
            await _context.SaveChangesAsync();
            return videodata;
        }

        public async Task<GetAllVideoDataToController> SendVideoMetaData(int id)
        {
            var data =await _context.VideoStores.Include(e=>e.SpriteFilesStores).FirstOrDefaultAsync(e => e.Id == id);
            var mappeddata = _mapper.Map<GetAllVideoDataToController>(data);
            return mappeddata;

        }
    }
}
