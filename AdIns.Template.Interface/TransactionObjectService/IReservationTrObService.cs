using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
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
        Task<Reservation> GetReservationByIdNo(ReqByNameObj req);
        Task<Reservation> GetReservationByGuestId(ReqByIdObj req);
        Task<ResReservationObj> GetReservationDetailsByReservationId (ReqByIdObj req);
    }
}
