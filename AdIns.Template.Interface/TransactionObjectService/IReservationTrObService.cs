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
        Task<Reservation> GetReservationByIdNo(ReqByCodeObj req);
        Task<Reservation> GetReservationByRoomId(ReqByIdObj req);
        Task<ResReservationObj> GetReservationByReservNo(ReqByCodeObj req);
    }
}
