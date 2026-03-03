using AdIns.DataModel;
using DocumentFormat.OpenXml.Office.CustomUI;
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
    public class RoomType : BaseEntity
    {
        public RoomType()
        {
            RoomType_Room = new HashSet<Room>();
        }

        [Key]
        [Column("ROOM_TYPE_ID")]
        public long RoomTypeId { get; set; }
        [InverseProperty(nameof(Room.Room_RoomType))]
        public virtual ICollection<Room> RoomType_Room { get; set; }

        [Column("ROOM_TYPE_CODE")]
        [Required, StringLength(13)]
        public string RoomTypeCode { get; set; }

        [Column("ROOM_TYPE_NAME")]
        [Required, StringLength(100)]
        public string RoomTypeName { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        public bool IsActive { get; set; }


    }
}
