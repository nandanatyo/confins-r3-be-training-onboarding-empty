using AdIns.DataModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("ROOM")]
    public partial class Room : BaseEntity
    {
        public Room()
        {
            Room_Reservations = new HashSet<Reservation>();
        }

        [Key]
        [Column("ROOM_ID")]
        public long RoomId { get; set; }

        [Column("ROOM_NUMBER")]
        [Required, StringLength(100)]
        public string RoomNumber { get; set; }

        [Column("ROOM_STAT")]
        [Required, StringLength(100)]
        public string RoomStat { get; set; }

        [Column("ROOM_TYPE_ID")]
        [Required]
        public long RoomTypeId { get; set; }

        [Column("PRICE_PER_NIGHT")]
        [Required]
        public decimal PricePerNight { get; set; }

        [Column("MAX_CAPACITY")]
        [Required]
        public int MaxCapacity { get; set; }

        [Column("CONNECTED_ROOM_ID")]
        public long? ConnectedRoomId { get; set; }

        [ForeignKey(nameof(RoomTypeId))]
        [InverseProperty(nameof(RoomType.RoomType_Rooms))]
        public virtual RoomType Room_RoomType { get; set; }

        [ForeignKey(nameof(ConnectedRoomId))]
        public virtual Room ConnectedRoom { get; set; }

        [InverseProperty(nameof(Reservation.Reservation_Room))]
        public virtual ICollection<Reservation> Room_Reservations { get; set; }
    }
}