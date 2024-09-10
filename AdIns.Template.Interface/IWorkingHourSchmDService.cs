using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.HolidaySchmD;
using AdIns.Template.DTO.Response.WorkingHourSchm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface
{
    public interface IWorkingHourSchmDService
    {
        Task<WorkingHourSchmD> GetWorkingHourSchmDByWorkingHourSchmDay(string WorkingHourSchmHId);
        Task<WorkingHourSchmD> GetWorkingHourSchmDForUpdateByWorkingHourSchmHId(long WorkingHourSchmHId);
        Task<WorkingHourSchmD> GetWorkingHourSchmDByWorkingHourSchmHId(long WorkingHourSchmHId);
        Task<ResListWorkingHourSchmD> GetListWorkingHourSchmDByWorkingHourSchmHId(long workingHourSchmHId);
        Task<ResListTotalCountHolidaySchmDObj> GetListTotalCountHolidaySchmDGroupedByHolidaySchmHId();
    }
}
