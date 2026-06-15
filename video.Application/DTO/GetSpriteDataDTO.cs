using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace video.Application.DTO
{
    public class GetSpriteDataDTO
    {
        public int SpriteId { get; set; }
        public string SpriteFilePath { get; set; }
        public int SequenceNumber { get; set; }
        public int VideoId { get; set; }
    }
}
