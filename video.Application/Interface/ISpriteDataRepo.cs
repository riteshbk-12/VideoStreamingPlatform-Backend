using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using video.Application.DTO;

namespace video.Application.Interface
{
    public interface ISpriteDataRepo
    {
        public Task PostSpritedata(PostSpritedataDTO dto);
        public Task<GetSpriteDataDTO> GetSpriteData(int Id);
    }
}
