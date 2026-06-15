using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace video.Domain.Model
{
    public class VideoStore
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Video_URL { get; set;}
        
        public string? Thumbnail_url { get; set; }
        public double Duration { get; set; }
        public string PreviewVTTPath { get; set; }
        public int Created_By { get; set; }
        public DateTime Created_AT { get; set; }
        public int? Modify_By { get; set; }
        public DateTime? Modify_AT { get; set; }
        public int? Deleted_By { get; set; }
        public DateTime? Deleted_AT { get; set; }
        public List<SpriteFilesStore> SpriteFilesStores { get; set; }



    }
}
