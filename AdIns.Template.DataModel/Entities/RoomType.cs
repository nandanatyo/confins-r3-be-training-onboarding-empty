using AdIns.DataModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("ROOM_TYPE")]
    public partial class RoomType : BaseEntity
    {
        public RoomType()
        {
            RoomType_Rooms = new HashSet<Room>();
        }

        [Key]
        [Column("ROOM_TYPE_ID")]
        public long RoomTypeId { get; set; }

        [Column("ROOM_TYPE_CODE")]
        [Required, StringLength(13)]
        public string RoomTypeCode { get; set; }

        [Column("ROOM_TYPE_NAME")]
        [Required, StringLength(100)]
        public string RoomTypeName { get; set; }

        [Column("IS_ACTIVE")]
        [Required, StringLength(1)]
        public string IsActive { get; set; }

        [InverseProperty(nameof(Room.Room_RoomType))]
        public virtual ICollection<Room> RoomType_Rooms { get; set; }
    }
}   