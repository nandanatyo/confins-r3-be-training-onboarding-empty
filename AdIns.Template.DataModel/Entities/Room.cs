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
    [Table("ROOM")]
    public class Room : BaseEntity
    {
        public Room()
        {
            ConnectedRooms = new HashSet<Room>();
            Reservations = new HashSet<Reservation>();
        }

        [Key]
        [Column("ROOM_ID")]
        public long RoomId { get; set; }

        [Required]
        [Column("ROOM_NUMBER")]
        [StringLength(100)]
        public string RoomNumber { get; set; }

        [Required]
        [Column("ROOM_STAT")]
        [StringLength(100)]
        public string RoomStat { get; set; }

        [Required]
        [Column("ROOM_TYPE_ID")]
        public long RoomTypeId { get; set; }

        [Required]
        [Column("PRICE_PER_NIGHT", TypeName = "decimal(17, 2)")]
        public decimal PricePerNight { get; set; }

        [Required]
        [Column("MAX_CAPACITY")]
        public int MaxCapacity { get; set; }

        [Column("CONNECTED_ROOM_ID")]
        public long? ConnectedRoomId { get; set; }

        [ForeignKey(nameof(ConnectedRoomId))]
        public virtual Room ConnectedRoom { get; set; }

        public virtual ICollection<Room> ConnectedRooms { get; set; }

        [ForeignKey(nameof(RoomTypeId))]
        public virtual RoomType RoomType { get; set; }

        public virtual ICollection<Reservation> Reservations { get; set; }
    }
}
