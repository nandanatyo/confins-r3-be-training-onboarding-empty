using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IReservationTrService
    {
        Task AddNewReservation(ReqReservationObj request);
        Task CancelReservation(ReqByReservationIdObj request);
        Task EditReservation(ReqReservationObj request);
    }
}
