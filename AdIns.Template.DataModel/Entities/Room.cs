using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("ROOM")]
    public partial class Room : BaseEntity
    {
        // Relationship
        public Room()
        {
            Room_Reservations = new HashSet<Reservation>();
        }
        // Entity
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

        [Column("PRICE_PER_NIGHT", TypeName ="decimal(17,2)")]
        [Required]
        public decimal PricePerNight { get; set; }

        [Column("MAX_CAPACITY")]
        [Required]
        public int MaxCapacity { get; set; }

        [Column("CONNECTED_ROOM_ID")]
        [AllowNull]
        public long? ConnectedRoomId { get; set; }

        // Inverse Property
        [ForeignKey(nameof(RoomTypeId))]
        [InverseProperty(nameof(RoomType.RoomType_Rooms))]
        public virtual RoomType Room_RoomType { get; set; }

        [InverseProperty(nameof(Reservation.Reservation_Room))]
        public virtual ICollection<Reservation> Room_Reservations { get; set; }
    }
}
