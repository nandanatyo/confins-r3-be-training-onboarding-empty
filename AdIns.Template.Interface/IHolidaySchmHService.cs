using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.HolidaySchmD;
using AdIns.Template.DTO.Request.HolidaySchmH;
using AdIns.Template.DTO.Response.HolidaySchmD;
using AdIns.Template.DTO.Response.HolidaySchmH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface
{
    public interface IHolidaySchmHService
    {
        Task<ResListHolidaySchmHWithoutDetailsObj> GetListActiveHolidaySchmH();

        Task<ResListHolidaySchmHWithoutDetailsObj> GetListEmptyHolidaySchmH();
        Task<ResListHolidaySchmDObj> GetListHolidaySchmDWithinRangeByHolidaySchmHId(ReqGetListRangeOfHolidaySchmD request);
        Task<ResponseSuccessObj> AddHolidaySchmH(ReqAddHolidaySchmHObj request);
        Task<ResponseSuccessObj> AddRangeHolidaySchmH(ReqAddRangeHolidaySchmHObj request);
        Task<ResponseSuccessObj> UpdateHolidaySchmH(ReqUpdateHolidaySchmHobj request);
        Task<ResponseSuccessObj> DeleteHolidaySchmH(ReqDeleteHolidaySchmHObj request);
        Task<ResponseSuccessObj> DeleteRangeHolidaySchmH(ReqDeleteRangeHolidaySchmHObj request);
        Task<ResponseSuccessObj> DeleteNonPublicHolidayExistHolidaySchmH();

    }
}
