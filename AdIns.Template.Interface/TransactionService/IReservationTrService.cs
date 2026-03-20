using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Responses.Reservation;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IReservationTrService
    {
        Task<ResReservationObj> AddReservation(ReqAddEditReservationObj req);
        Task<ResReservationObj> EditReservation(ReqAddEditReservationObj req);
        Task DeleteReservation(long reservationId);
        Task DeleteHouseKeepingTaskViaIntegration_RichardC(ReqDeleteHouseKeepingObj request);
    }
}
