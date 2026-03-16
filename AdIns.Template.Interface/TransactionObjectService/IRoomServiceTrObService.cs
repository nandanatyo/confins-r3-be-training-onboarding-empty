using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.DTO.Response.RoomService;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomServiceTrObService
    {
        Task<ResListRoomServiceObj> GetRoomServicesByReservation(ReqByIdObj req);
        Task<ResReservationObj> GetRoomServicesByReservationNumber(ReqByNoObj req);
    }
}
