using AdIns.Template.DataModel.Entities;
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
        Task<Reservation> AddReservation(ReqAddReservationObj request);
        Task<Reservation> UpdReservation(ReqUpdReservationObj request);

        Task DeleteHouseKeepingTaskViaIntegration(ReqDelHouseKeepingObj request);
    }
}
