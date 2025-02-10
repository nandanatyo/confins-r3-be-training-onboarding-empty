using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Payment
{
    public class ReqPaymentObj : BaseRequestObj
    {
        [Required(ErrorMessage = "Reservation ID cannot be empty")]
        public long ReservationId { get; set; }

        [Required(ErrorMessage = "Payment Date cannot be empty")]
        public DateTime PaymentDt { get; set; }

        [Required(ErrorMessage = "Payment Amount cannot be empty")]
        public decimal PaymentAmt { get; set; }

        [DataType(DataType.Text)]
        [StringLength(10, ErrorMessage = "Payment Method Description cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Payment Method Description cannot be empty")]
        public string PaymentMethod { get; set; }
    }
}
