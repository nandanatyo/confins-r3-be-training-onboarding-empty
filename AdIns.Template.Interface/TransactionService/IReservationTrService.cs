using System;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Reservation;

namespace AdIns.Template.Interface.TransactionService
{
	public interface IReservationTrService
	{
		Task AddReservation(ReqAddReservationAndListRoomServiceObj request);
		Task UpdateReservation(ReqUpdateReservationObj request);
	}
}

