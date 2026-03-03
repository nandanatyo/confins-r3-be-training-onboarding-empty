using AdIns.DataModel;
using DocumentFormat.OpenXml.Wordprocessing;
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

        //CONSTRUCTOR kalo ada 1 to many, tapi diisni gaada one to many jadi ga pake constructor
        [Key]
        [Column("ROOM_ID")]
        public long RoomId { get; set; }

        [Column("ROOM_NUMBER")]
        [StringLength(100)]
        [Required]
        public string RoomNumber { get; set; }

        [Column("ROOM_STAT")]
        [StringLength(100)]
        [Required]
        public string RoomStat { get; set; }


        //foreign key ke ROOM_TYPE
        [Column("ROOM_TYPE_ID")]
        public long RoomTypeId { get; set; }

        [Column("PRICE_PER_NIGHT", TypeName = "decimal(17,2)")]
        [Required]
        public decimal PricePerNight { get; set; }

        [Column("MAX_CAPACITY")]
        [Required]
        public int MaxCapacity { get; set; }

        //foreign key CONNECTED_ROOM_ID
        [Column("CONNECTED_ROOM_ID")]
        [Required]
        public long ConnectedRoomId { get; set; }

        //inverse property

        //inverse ke ROOM_TYPE
        [ForeignKey(nameof(RoomTypeId))]
        [InverseProperty(nameof(RoomType.Rooms))]
        public virtual RoomType RoomTypes { get; set; }

        //inverse ke RESERVATION
        [InverseProperty(nameof(Reservation.Rooms))]
        public virtual ICollection<Reservation> Reservations { get; set; }
    }
}
