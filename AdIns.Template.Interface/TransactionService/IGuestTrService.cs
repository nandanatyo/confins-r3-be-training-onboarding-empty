using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Foundation.DTO.Response.Cust;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.Guest;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IGuestTrService
    {
        Task<ResGuestObj> AddGuest(ReqAddGuestObj req);
        Task<ResGuestObj> EditGuest(ReqEditGuestObj req);
        Task DeleteGuest(ReqGetByIdObj req);
    }
}