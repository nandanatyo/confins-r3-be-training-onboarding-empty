using AdIns.DataModel;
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
    public partial class Room : BaseEntity
    {
        public Room()
        {
            ChildRooms = new HashSet<Room>();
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

        [Column("PRICE_PER_NIGHT", TypeName = "decimal(17,2)")]
        [Required]

        public decimal PricePerNight { get; set; }

        [Column("MAX_CAPACITY")]
        [Required]

        public int MaxCapacity { get; set; }

        [Column("RESERVATION_ID")]

        public long ReservationId { get; set; }

        [Column("ROOM_TYPE_ID")]

        public long RoomTypeId { get; set; }

        [Column("CONNECTED_ROOM_ID")]
        [AllowNull]
        public long? ConnectedRoomId { get; set; }

        // Inverse property
        [ForeignKey(nameof(ReservationId))]


        [InverseProperty(nameof(Reservation.Rooms))]

        public virtual Reservation Reservations { get; set; }

        [ForeignKey(nameof(RoomTypeId))]


        [InverseProperty(nameof(RoomType.Rooms))]

        public virtual RoomType RoomTypes { get; set; }

        [ForeignKey(nameof(ConnectedRoomId))]
        [InverseProperty(nameof(ChildRooms))]
        public virtual Room ParentRooms { get; set; }

        [InverseProperty(nameof(ParentRooms))]
        public virtual ICollection<Room> ChildRooms { get; set; }









    } 
}
