using AdIns.DataModel;
using NPOI.POIFS.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("ROOM")]
    public partial class Room : BaseEntity
    {
        public Room()
        {
            ConnectedRooms = new HashSet<Room>();
        }

        //Entity
        [Key]
        [Column("ROOM_ID")]

        public long RoomID { get; set; }

        [Column("ROOM_NUMBER")]
        [Required]
        [StringLength(100)]
        public string RoomNumber { get; set; }

        [Column("ROOM_STAT")]
        [Required]
        [StringLength(100)]
        public string RoomStat { get; set; }

        [ForeignKey("ROOM_TYPE_ID")]
        [Required]
        public long RoomTypeID { get; set; }

        [Column("PRICE_PER_NIGHT", TypeName = "numeric(17,2)")]
        [Required]
        public decimal PricePerNight { get; set; }

        [Column("MAX_CAPACITY")]
        [Required]
        public int MaxCapacity { get; set; }

        [Column("CONNECTED_ROOM_ID")]
        public long? ConnectedRoomId { get; set; }

        [ForeignKey(nameof(ConnectedRoomId))]
        public virtual Room ConnectedRoom { get; set; }

        public virtual ICollection<Room> ConnectedRooms { get; set; }

        //declare fk ROOM_TYPE_ID (one too one)

        [ForeignKey(nameof(RoomTypeID))]
        [InverseProperty(nameof(RoomType.Rooms))]
        public virtual RoomType RoomTypes { get; set; }

        //Inverse property (one too many)
        [InverseProperty(nameof(Reservation.Rooms))]
        public virtual Reservation Reservations { get; set; }
    }
}