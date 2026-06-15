using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace video.Application.DTO
{
    public class GetVTTStreamDTO
    {
        public Stream VTTFile { get; set; }
        public string FileType { get; set; }
    }
}
