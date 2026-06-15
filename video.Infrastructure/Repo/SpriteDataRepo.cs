using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using video.Application.DTO;
using video.Application.Interface;
using video.Domain.Model;
using video.Infrastructure.Data;

namespace video.Infrastructure.Repo
{
    public class SpriteDataRepo : ISpriteDataRepo
    {
        private readonly IMapper _mapper;
        private readonly ApplicationDBContext _context;        
        public SpriteDataRepo(IMapper mapper, ApplicationDBContext context)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<GetSpriteDataDTO> GetSpriteData(int videoId)
        {
            var data =await _context.SpriteFilesStores.FirstOrDefaultAsync(e => e.VideoId == videoId);
            var mappeddata = _mapper.Map<GetSpriteDataDTO>(data);
            return mappeddata;

        }

        public async Task PostSpritedata(PostSpritedataDTO dto) 
        {
            var mappeddata = _mapper.Map<SpriteFilesStore>(dto);
            await _context.SpriteFilesStores.AddAsync(mappeddata);
            await _context.SaveChangesAsync();
        }
       
    }
}
