using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace video.Application.DTO
{
    public class GetAllVideoDataToController
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Video_URL { get; set; }

        public string? Thumbnail_url { get; set; }
        public string PreviewVTTPath { get; set; }
        public double Duration { get; set; }
        public List<GetSpriteDataDTO> GetSpriteDatas { get; set; }
    }
}
