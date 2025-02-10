using AdIns.DataModel;
using Microsoft.EntityFrameworkCore;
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
    [Index(nameof(ConnectedRoomId), Name = "IX_Room_Parent")]
    public partial class Room : BaseEntity
    {
        public Room()
        {
            Room_Reservation = new HashSet<Reservation>();
            ChildRoom = new HashSet<Room>();
        }

        [Key]
        [Column("ROOM_ID")]
        public long RoomId { get; set; }

        [Column("ROOM_NUMBER")]
        [Required, StringLength(3)]
        public string RoomNumber { get; set; }

        [Column("ROOM_TYPE_ID")]
        [Required]
        public long RoomTypeId { get; set; }

        [Column("PRICE_PER_NIGHT")]
        [Required]
        public decimal PricePerNight {  get; set; }

        [Column("ROOM_STAT")]
        [Required, StringLength(100)]
        public string RoomStat { get; set; }

        [Column("MAX_CAPACITY")]
        [Required]
        public int MaxCapacity { get; set; }

        [Column("CONNECTED_ROOM_ID")]
        public long? ConnectedRoomId { get; set; }

        //Inverse Properties
        //InverseProperty Room - Reservation
        [InverseProperty(nameof(Reservation.Reservation_Room))]
        public virtual ICollection<Reservation> Room_Reservation { get; set; }

        //InverseProperty RoomType - Room
        [ForeignKey(nameof(RoomTypeId))]
        [InverseProperty(nameof(RoomType.RoomType_Room))]
        public virtual RoomType Room_RoomType { get; set; }

        //InverseProperty Room - Room (Parent Room - Child Room)
        [ForeignKey(nameof(ConnectedRoomId))]

        [InverseProperty(nameof(ChildRoom))]
        public virtual Room ParentRoom { get; set; }

        [InverseProperty(nameof(ParentRoom))]
        public virtual ICollection<Room> ChildRoom { get; set; }
    }
}
