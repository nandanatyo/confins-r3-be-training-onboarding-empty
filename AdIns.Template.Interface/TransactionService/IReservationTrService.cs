using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.Interface.TransactionObjectService;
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
        Task<ResReservationObj> EditReservation(ReqEditReservationObj req);
        Task DeleteReservation(long reservationId);
    }
}
