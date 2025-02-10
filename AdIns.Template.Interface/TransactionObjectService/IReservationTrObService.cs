using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Reservation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IReservationTrObService
    {
        Task<List<Reservation>> GetReservationListByGuestId(ReqByIdObj request);
        Task<RoomService> GetRoomServiceByReservationId(ReqByIdObj req);
        Task<Reservation> GetRoomServiceByReservationNo(ReqByCodeObj req);
        Task<string> GenerateReservationNo();
        Task<ResListReservationDetailObj> GetReservationDetailByReservationNo(ReqByCodeObj req);
    }
}
