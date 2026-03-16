using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Reservation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IReservationTrObService
    {
        Task<ResListRoomServiceObj> GetReservationDetailsByResNo(ReqByNameObj req);

        Task<ResListRoomServiceObj> GetRoomServiceByResNo(ReqByNameObj req); //sengaja dibuat di reservation biar ga repot bikin controller lagi
    }
}
