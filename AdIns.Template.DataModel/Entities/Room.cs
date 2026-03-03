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
            Reservations = new HashSet<Reservation>();
            LinkedRooms = new HashSet<Room>();
        }

        [Key]
        [Column("ROOM_ID")]
        public long RoomId { get; set; }

        [Column("ROOM_NUMBER")]
        [Required]
        [StringLength(100)]
        public string RoomNumber { get; set; }

        [Column("ROOM_STAT")]
        [Required]
        [StringLength(100)]
        public string RoomStat { get; set; }

        [Column("ROOM_TYPE_ID")]
        [Required]
        public long RoomTypeId { get; set; }

        [Column("PRICE_PER_NIGHT", TypeName = "decimal (17, 2)")]
        [Required]
        public decimal PricePerNight { get; set; }

        [Column("MAX_CAPACITY")]
        [Required]
        public int MaxCapacity { get; set; }

        [Column("CONNECTED_ROOM_ID")]
        public long? ConnectedRoomId { get; set; }

        // Navigation
        [ForeignKey(nameof(RoomTypeId))]
        [InverseProperty(nameof(RoomType.Rooms))]
        public virtual RoomType RoomTypes { get; set; }

        [InverseProperty(nameof(Reservation.Rooms))]
        public virtual ICollection<Reservation> Reservations { get; set; }

        [ForeignKey(nameof(ConnectedRoomId))]
        [InverseProperty(nameof(LinkedRooms))]
        public virtual Room ConnectedRoom { get; set; }

        [InverseProperty(nameof(ConnectedRoom))]
        public virtual ICollection<Room> LinkedRooms { get; set; }
    }
}