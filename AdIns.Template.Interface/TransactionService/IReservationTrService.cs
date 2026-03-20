using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.reservation;
using AdIns.Template.DTO.Response.reservation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IReservationTrService
    {
        Task AddReservation(ReqAddReservationObj req);
        Task EditReservation(ReqEditReservationObj req);
        Task<ResListReservationObj> GetReservationDetailByReservationIdNo(GetByCodeObj req);
        Task<ResListReservationObj> GetReservationDetailByReservationId(ReqByIdObj req);
        Task DeleteHouseKeepingTaskViaIntegration_Nathan(GetByCodeObj req);
    }
}
