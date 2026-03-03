using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IReservationTrService
    {
        Task<Reservation> AddReservation(ReqAddReservationObj request);
        Task EditReservation(ReqEditReservationObj request);
        Task DeleteReservation(ReqByIdObj request);
    }
}
