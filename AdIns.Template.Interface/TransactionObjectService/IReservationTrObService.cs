using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Responses.Reservation;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IReservationTrObService
    {
        Task<Reservation> GetReservationByIdNo(ReqByIdNoObj req);
        Task<ResReservationObj> GetReservationByReservationId(ReqByIdObj req);

    }
}
