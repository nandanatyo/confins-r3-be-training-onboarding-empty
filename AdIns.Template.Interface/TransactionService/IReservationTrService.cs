using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IReservationTrService
    {
        Task AddReservation(ReqNewReservationObj req);
    }
}
