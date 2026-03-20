using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Request.Room;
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
        Task<ResReservationObj> AddReservation(ReqAddReservationObj req);

        Task DeleteHouseKeepingTaskViaIntegration(ReqDeleteHouseKeepingTaskObj req);
        Task<ResReservationObj> UpdateReservation(ReqUpdateReservationObj req);
    }
}
