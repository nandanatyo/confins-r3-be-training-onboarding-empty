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
    public class RoomType : BaseEntity
    {
        //Relationship
        public RoomType()
        {
            RoomTypeRooms = new HashSet<Room>();
        }

        //Entity
        [Key]
        [Column("ROOM_TYPE_ID")]
        public long RoomTypeId { get; set; }

        [Column("ROOM_TYPE_CODE")]
        [Required]
        [StringLength(13)]
        public string RoomTypeCode { get; set; }

        [Column("ROOM_TYPE_NAME")]
        [Required]
        [StringLength(100)]
        public string RoomTypeName { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        [StringLength(1)]
        public string IsActive { get; set; }

        //inverse property
        [InverseProperty(nameof(Room.RoomRoomType))]
        public virtual ICollection<Room> RoomTypeRooms { get; set; }
    }
}
