using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Request.RoomService;
using AdIns.Template.DTO.Response.Room;
using AdIns.Template.DTO.Response.RoomService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomTrObService
    {
        Task<Room> GetById(ReqByIdObj req);

        Task Insert(Room room);

        Task Update(Room room);

        Task Remove(Room room);

        Task<bool> Exists(ReqByIdObj roomId);

        Task<bool> IsRoomUsedInReservation(ReqByIdObj roomId);

        Task<int> CountConnectedRooms(ReqByIdObj roomId);

        Task<bool> RoomTypeExists(ReqByIdObj roomTypeId);

        Task<ResListRoomPagingObj> GetAllRooms();

        Task<ResRoomObj> GetRoomByRoomNumber(ReqByCodeObj req);

        Task<ResListRoomTypeObj> GetAllRoomTypes();

        Task<ResRoomViewObj> GetRoomById(ReqByIdObj req);

        Task<bool> RoomNumberExists(ReqByCodeObj req);

        Task<ResListRoomServiceObj> GetRoomServicesByReservationNo(ReqByCodeObj reservationNo);

        Task<bool> IsRoomBooked(long roomId, DateTime checkIn, DateTime checkOut);

        //Task<ResRoomServiceObj> AddRoomService(ReqAddRoomServiceObj req);



    }
}
