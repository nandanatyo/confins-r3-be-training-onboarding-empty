using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.DTO.Response.Room;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IReservationTrObService
    {
        Task<Reservation> GetReservationById(ReqByIdObj reservationId);
        Task InsertReservation(Reservation reservation);
        Task UpdateReservation(Reservation reservation);
        Task RemoveReservation(Reservation reservation);
        Task InsertRoomServices(List<RoomService> services);
        Task RemoveRoomServicesByReservationId(ReqByIdObj reservationId);
        Task<string> GenerateReservationNo();
        Task<ResReservationObj> GetReservationByReservationCode(ReqByCodeObj reservationCode);
    }
}
