using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("ROOM")]
    public class Room
    {
        // m-1 room_type x
        // 1-m room x
        // 1-m reservation x
        public Room()
        {
            this.ConnectedRooms = new HashSet<Room>();
            this.Reservations = new HashSet<Reservation>();
        }
        [Column("ROOM_ID")]
        [Key]
        public long RoomId { get; set; }

        [Column("ROOM_NUMBER")]
        [Required, StringLength(100)]
        public string RoomNumber { get; set;}
        
        [Column("ROOM_STAT")]
        [Required, StringLength(100)]
        public string RoomStat { get; set; }

        [Column("ROOM_TYPE_ID")]
        public long RoomTypeId { get; set; }

        [Column("PRICE_PER_NIGHT", TypeName = "decimal(17, 2)")]
        [Required]
        public decimal PricePerNight { get; set; }

        [Column("MAX_CAPACITY")]
        [Required]
        public int MaxCapacity { get; set; }

        [Column("CONNECTED_ROOM_ID")]
        [AllowNull]
        public long? ConnectedRoomId { get; set; }

        [InverseProperty(nameof(RoomType.Rooms))]
        [ForeignKey(nameof(RoomTypeId))]
        public virtual RoomType Room_Type { get; set; }

        [InverseProperty(nameof(Room.ConnectedRooms))]
        [ForeignKey(nameof(ConnectedRoomId))]
        public virtual Room MasterRoom { get; set; }

        [InverseProperty(nameof(Room.MasterRoom))]
        public virtual ICollection<Room> ConnectedRooms { get; set;}

        [InverseProperty(nameof(Reservation.Room))]
        public virtual ICollection<Reservation> Reservations  { get; set; }
    }
}
