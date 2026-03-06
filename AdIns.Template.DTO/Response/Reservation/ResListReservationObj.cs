using AdIns.DataModel.Base;
using System.Collections.Generic;

namespace AdIns.Template.DTO.Response.Reservation
{
    public class ResListReservationObj : BaseResponseObj   
    {
        public List<ResReservationObj> ReservationList { get; set; } = new List<ResReservationObj>();
    }
}
