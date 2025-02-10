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
            RoomType_Room = new HashSet<Room>();
        }

        [Key]
        [Column("ROOM_TYPE_ID")]
        public long RoomTypeId { get; set; }

        [Column("ROOM_TYPE_NAME")]
        [Required, StringLength(50)]
        public string RoomTypeName { get; set; }

        [Column("IS_ACTIVE")]
        [Required, StringLength(1)]
        public char IsActive { get; set; }

        //Inverse Properties
        //InverseProperty RoomType - Room
        [InverseProperty(nameof(Room.Room_RoomType))]
        public virtual ICollection<Room> RoomType_Room { get; set; }

    }
}
