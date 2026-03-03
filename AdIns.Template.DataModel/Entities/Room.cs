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
        //Relationship
        public Room()
        {
            RoomReservations = new HashSet<Reservation>();
        }

        //Entity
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

        [Column("PRICE_PER_NIGHT", TypeName = "decimal(17,2)")]
        [Required]
        public decimal PricePerNight { get; set; }

        [Column("MAX_CAPACITY")]
        [Required]
        public int MaxCapacity { get; set; }

        
        [Column("CONNECTED_ROOM_ID")]
        public long? ConnectedRoomId { get; set; }

        //inverse property
        [InverseProperty(nameof(Reservation.ReservationRoom))]
        public virtual ICollection<Reservation> RoomReservations { get; set; }

        [ForeignKey(nameof(RoomTypeId))]
        [InverseProperty(nameof(RoomType.RoomTypeRooms))]
        public virtual RoomType RoomRoomType { get; set; }
    }
}
