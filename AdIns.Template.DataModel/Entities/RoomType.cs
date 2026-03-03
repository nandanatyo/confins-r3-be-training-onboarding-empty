using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("ROOM_TYPE")]
    public partial class RoomType : BaseEntity
    {
        public RoomType()
        {
            Rooms = new HashSet<Room>();
        }

        [Key]
        [Column("ROOM_TYPE_ID")]
        public long RoomTypeId { get; set; }

        [Required]
        [Column("ROOM_TYPE_CODE")]
        [StringLength(13)]
        public string RoomTypeCode { get; set; }

        [Required]
        [Column("ROOM_TYPE_NAME")]
        [StringLength(100)]
        public string RoomTypeName { get; set; }

        [Required]
        [Column("IS_ACTIVE")]
        public bool IsActive { get; set; }

        public virtual ICollection<Room> Rooms { get; set; }
    }
}
