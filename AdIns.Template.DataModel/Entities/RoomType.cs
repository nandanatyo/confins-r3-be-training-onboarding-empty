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
        //constructor kalo ada relation 1 to many
        public RoomType()
        {
            Rooms = new HashSet<Room>();
        }

        //entity
        [Key]
        [Column("ROOM_TYPE_ID")]
        public long RoomTypeId { get; set; }

        [Column("ROOM_TYPE_CODE")]
        [StringLength(12)]
        [Required]
        public string RoomTypeCode { get; set; }

        [Column("ROOM_TYPE_NAME")]
        [StringLength(100)]
        [Required]
        public string RoomTypeName { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        public bool IsActive { get; set; }

        //inverse property
        [InverseProperty(nameof(Room.RoomTypes))]
        public virtual ICollection<Room> Rooms { get; set; }



    }
}
