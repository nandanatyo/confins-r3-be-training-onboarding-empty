using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Response.Reservation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IReservationTrService
    {
        Task<ResReservationObj> AddAndEditReservation (ReqAddEditReservationObj req);
        Task DeleteReservation(long reservationId);
    }
}