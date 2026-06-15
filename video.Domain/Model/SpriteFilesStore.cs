using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace video.Domain.Model
{
    public class SpriteFilesStore
    {
        [Key]
        public int SpriteId { get; set; }
        public string SpriteFilePath { get; set; }
        public int SequenceNumber { get; set; }
        [ForeignKey("VideoStore")]
        public int VideoId { get; set; }
        public int Created_By { get; set; }
        public DateTime Created_AT { get; set; }
        public int? Modify_By { get; set; }
        public DateTime? Modify_AT { get; set; }
        public int? Deleted_By { get; set; }
        public DateTime? Deleted_AT { get; set; }
        public VideoStore Video { get; set; }
    }
}
