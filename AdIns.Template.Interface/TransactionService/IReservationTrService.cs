using AdIns.Template.DataModel.Entities;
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
        Task<Reservation> AddReservation(ReqAddReservationAndRoomServiceObj request);

        Task<Reservation> EditReservation(ReqAddReservationAndRoomServiceObj request);

        Task<Reservation> AddEditReservation(ReqAddReservationAndRoomServiceObj request);

        Task DeleteHouseKeepingTaskViaIntegration_Darlene(ReqDeleteHouseKeepingTaskObj request);

    }
}
