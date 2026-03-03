using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IReservationTrService
    {
        Task AddReservation(ReqAddEditReservationObj request);
        Task<Reservation> EditReservation(ReqAddEditReservationObj request);
        Task DeleteReservation(ReqByIdObj req);
    }
}
