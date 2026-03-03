using System;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Guest;

namespace AdIns.Template.Interface.TransactionService
{
	public interface IGuestTrService
	{
        Task AddGuest(ReqAddGuestObj request);
        Task UpdateGuest(ReqUpdateGuestObj request);
        Task DeleteGuest(ReqDeleteGuestObj request);
    }
}

