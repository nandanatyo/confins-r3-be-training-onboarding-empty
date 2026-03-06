using AdIns.DataModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using NPOI.POIFS.Properties;
using System;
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
        //Entity
        [Key]
        [Column("RESERVATION_ID")]

        public long ReservationID { get; set; }

        [Column("RESERVATION_ID_NO")]
        [Required]
        [StringLength(13)]
        public string ReservationIDNO { get; set; }

        [Column("GUEST_ID")]
        [Required]
        public long GuestID { get; set; }

        [Column("ROOM_ID")]
        [Required]
        public long RoomID { get; set; }

        [Column("CHECK_IN_DT")]
        [Required]
        public DateTime CheckInDT { get; set; }

        [Column("TOTAL_PRICE", TypeName = "numeric(17,2)")]
        [Required]
        public decimal TotalPrice { get; set; }

        // Navigation: a Reservation references a single Room
        [ForeignKey("RoomID")]
        [InverseProperty("Reservations")]
        public virtual Room Rooms { get; set; }

        //declare fk GUEST_ID (one to one)
        [ForeignKey("GuestID")]
        [InverseProperty("Reservations")]
        public virtual Guest Guests { get; set; }

        //Room services
        [InverseProperty("Reservation")]
        public virtual ICollection<RoomService> RoomServices { get; set; }

        //Payment services
        [InverseProperty("Reservations")]
        public virtual Payment Payments { get; set; }
    }
}