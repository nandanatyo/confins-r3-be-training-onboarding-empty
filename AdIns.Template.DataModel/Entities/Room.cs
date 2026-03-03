using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("ROOM")]

    public partial class Room : BaseEntity
    {
        //Relationship
        public Room()
        {
            Reservations = new HashSet<Reservation>();
            ConnectedRoom = new HashSet<Room>();
        }

        //Entity
        [Key]
        [Column("ROOM_ID")]
        [Required]
        public long RoomId { get; set; }


        [Column("ROOM_NUMBER")]
        [Required]
        [StringLength(100)]
        public string RoomNumber { get; set; }


        [Column("ROOM_STAT")]
        [Required]
        [StringLength(100)]
        public string RoomStat { get; set; }


        //ADD FK ROOM_TYPE_ID
        [Column("ROOM_TYPE_ID")]
        [Required]
        public long RoomTypeId { get; set; }
        [ForeignKey(nameof(RoomTypeId))]


        [Column("PRICE_PER_NIGHT")]
        [Required]
        public decimal PricePerNight { get; set; }


        [Column("MAX_CAPACITY")]
        [Required]
        public int MaxCapacity { get; set; }


        //ADD FK CONNECTED_ROOM_ID
        [Column("CONNECTED_ROOM_ID")]
        [Required]
        public long ConnectedRoomId { get; set; }
        [ForeignKey(nameof(ConnectedRoomId))]

        //Inverse Property
        [InverseProperty(nameof(Reservation.Rooms))]
        public virtual ICollection<Reservation> Reservations { get; set; }


        [InverseProperty(nameof(RoomType.Rooms))]
        public virtual RoomType RoomTypes { get; set; }


        [InverseProperty(nameof(ConnectedRoom))]
        public virtual Room ParentConnectedRoom { get; set; }

        [InverseProperty(nameof(ParentConnectedRoom))]
        public virtual ICollection<Room> ConnectedRoom { get; set; }

    }
}
