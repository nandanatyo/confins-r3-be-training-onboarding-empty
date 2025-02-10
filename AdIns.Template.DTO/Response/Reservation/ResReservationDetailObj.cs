using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Reservation
{
    public class ResReservationDetailObj
    {
        public string ReservationNo { get; set; }

        public long GuestId { get; set; }
        public DateTime CheckInDt { get; set; }

        public DateTime CheckOutDt { get; set; }

        public decimal TotalPrice { get; set; }

        public string RoomNumber { get; set; }
        public decimal PricePerNight { get; set; }
        public string ServiceDescr { get; set; }

        public decimal ServicePrice { get; set; }

        public DateTime ServiceDt { get; set; }
    }
}
