using AdIns.Template.DTO.Request.reservation;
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
    }
}
