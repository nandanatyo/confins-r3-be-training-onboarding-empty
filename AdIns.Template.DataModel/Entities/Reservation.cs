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
    [Table("RESERVATION")]
    public partial class Reservation : BaseEntity
    {
        public Reservation()
        {
            RoomServices = new HashSet<RoomService>();
        }
        [Key]
        [Column("RESERVATION_ID")]
        public long ReservationId { get; set; }

        [Required]
        [Column("RESERVATION_ID_NO")]
        [StringLength(13)]
        public string ReservationIdNo { get; set; }

        [Required]
        [Column("GUEST_ID")]
        public long GuestId { get; set; }

        [Required]
        [Column("ROOM_ID")]
        public long RoomId { get; set; }

        [Required]
        [Column("CHECK_IN_DT", TypeName = "timestamp")]
        public DateTime CheckInDt { get; set; }

        [Required]
        [Column("TOTAL_PRICE", TypeName = "decimal(17,2)")]
        public decimal TotalPrice { get; set; }

        [AllowNull]
        [Column("CHECK_OUT_DT", TypeName = "timestamp")]
        public DateTime CheckOutDt { get; set;}

        [ForeignKey("GuestId")]
        public virtual Guest Guest { get; set; }

        [ForeignKey("RoomId")]
        public virtual Room Room { get; set; }

        public virtual Payment Payment { get; set; }
        public virtual ICollection<RoomService> RoomServices { get; set; }
    }
}
