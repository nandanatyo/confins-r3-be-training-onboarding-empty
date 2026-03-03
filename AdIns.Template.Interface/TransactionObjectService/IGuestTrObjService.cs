using System;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Guest;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.General;

namespace AdIns.Template.Interface.TransactionObjectService
{
	public interface IGuestTrObjService
	{
        Task<Guest> GetGuestByGuestIdNo (ReqGuestByGuestIdNoObj request);
        Task<Guest> GetGuestByGuestId(ReqByIdObj request);
    }
}

