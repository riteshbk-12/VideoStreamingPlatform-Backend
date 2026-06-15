using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace video.Application.DTO
{
    public class AddVideoIntoDatabase
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Video_URL { get; set; }

        public string? Thumbnail_url { get; set; }
        public double Duration { get; set; }
        public string PreviewVTTPath { get; set; }
        public int Created_By { get; set; }
        public DateTime Created_AT { get; set; }
    }
}
