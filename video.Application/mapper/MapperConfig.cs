using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using video.Application.DTO;
using video.Domain.Model;

namespace video.Application.mapper
{
    public class MapperConfig:Profile
    {
        public MapperConfig()
        {
            CreateMap<AddVideoIntoDatabase, VideoStore>().ReverseMap();
            CreateMap<SendVideoMetaDataDTO, VideoStore>().ReverseMap();
            CreateMap< VideoStore, GetAllVideoDataToController>()
                .ForMember(dest=>dest.GetSpriteDatas,opt=>opt.MapFrom(x=>x.SpriteFilesStores))
                .ReverseMap()
                .ForMember(dest=>dest.SpriteFilesStores,opt=>opt.Ignore());
            CreateMap<PostSpritedataDTO, SpriteFilesStore>().ReverseMap();
            CreateMap<GetSpriteDataDTO,SpriteFilesStore>().ReverseMap();
        }
    }
}
