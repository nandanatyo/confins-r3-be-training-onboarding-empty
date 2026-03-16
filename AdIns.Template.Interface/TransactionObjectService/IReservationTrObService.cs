using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Request;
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
        Task<Reservation> GetReservationById(ReqByIdObj request);
        Task<Reservation> GetReservationByGuestId(ReqByIdObj request);
        Task<ResReservationDataObj> GetReservationDataById(ReqByIdObj request);
    }
}
