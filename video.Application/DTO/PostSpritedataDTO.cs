using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace video.Application.DTO
{
    public class PostSpritedataDTO
    {

        public string SpriteFilePath { get; set; }
        public int SequenceNumber { get; set; }
        public int VideoId { get; set; }
        public int Created_By { get; set; }
        public DateTime Created_AT { get; set; }
    }
}
