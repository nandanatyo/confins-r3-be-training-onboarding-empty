using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IReservationTrObService
    {
        Task<Reservation> GetReservationByIdNo(ReqByNumberObj req);
        Task<Reservation> GetReservationByGuestId(ReqByIdObj req);
    }
}
