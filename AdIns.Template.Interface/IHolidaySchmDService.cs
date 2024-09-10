using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.HolidaySchmD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface
{
    public interface IHolidaySchmDService
    {
        Task<ResListHolidaySchmDObj> GetHolidaySchmDByHolidaySchmHId(long HolidaySchmHId);
        Task<ResListHolidaySchmDObj> GetHolidaySchmDForUpdateByHolidaySchmHId(long HolidaySchmHId);
        Task<HolidaySchmD> GetHolidaySchmDByHolidayDT(DateTime HolidayDT);
        Task<HolidaySchmD> GetHolidaySchmDForUpdateByHolidayDT(DateTime HolidayDT);
        Task<ResListTotalCountHolidaySchmDObj> GetListTotalCountHolidaySchmDGroupedByHolidaySchmHId();

    }
}
