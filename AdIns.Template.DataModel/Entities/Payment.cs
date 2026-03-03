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
    [Table("PAYMENT")]

    public partial class Payment : BaseEntity
    {
        //Relationship


        //Entity
        [Key]
        [Column("PAYMENT_ID")]
        [Required]
        public long PaymentId { get; set; }


        //Add FK RESERVATION_ID
        [Column("RESERVATION_ID")]
        [Required]
        public long ReservationId { get; set; }

        [ForeignKey(nameof(ReservationId))]


        [Column("PAYMENT_DT")]
        [Required]
        public DateTime PaymentDt { get; set; }


        [Column("PAYMENT_AMT")]
        [Required]
        public decimal PaymentAmt { get; set; }


        [Column("PAYMENT_METHOD")]
        [Required]
        [StringLength(10)]
        public string PaymentMethod { get; set; }

        //Inverse Property
        [InverseProperty(nameof(Reservation.Payments))]
        public virtual Reservation Reservations { get; set; }
    }
}
