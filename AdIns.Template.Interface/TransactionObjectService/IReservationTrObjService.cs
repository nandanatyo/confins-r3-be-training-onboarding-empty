using System;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Reservation;

namespace AdIns.Template.Interface.TransactionObjectService
{
	public interface IReservationTrObjService
	{
		Task<Reservation> GetReservationByReservationId (ReqReservationByReservationIdObj request);
	}
}

