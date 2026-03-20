using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Response.Guest;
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
        Task<ResListRoomServiceObj> GetReservationDetailsByResNo(ReqByNameObj req);
        Task<ResListRoomServiceObj> GetAllReservationByIdNo(ReqByNameObj req);

    }
}
