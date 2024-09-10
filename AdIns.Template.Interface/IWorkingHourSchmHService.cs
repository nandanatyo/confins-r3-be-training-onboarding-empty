using AdIns.Foundation.DTO.Request.Foundation.WorkingHourSchm;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.WorkingHourSchmH;
using AdIns.Template.DTO.Response.WorkingHourSchm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReqAddWorkingHourSchmHObj = AdIns.Template.DTO.Request.WorkingHourSchmH.ReqAddWorkingHourSchmHObj;

namespace AdIns.Template.Interface
{
    public interface IWorkingHourSchmHService
    {
        Task<WorkingHourSchmH> GetWorkingHourSchmHByWorkingHourSchmCode(string workingHourCode);
        Task<WorkingHourSchmH> GetWorkingHourById(long workingHourID);
        Task<ResListActiveWorkingHourSchmH> GetListActiveWorkingHourSchmH();
        Task<ResponseSuccessObj> AddWorkingHourSchmH(ReqAddWorkingHourSchmHObj request);
        Task<ResponseSuccessObj> DeleteWorkingHourSchmH(ReqDeleteWorkingHourSchmHObj request);
        Task<ResponseSuccessObj> UpdateWorkingHourSchmH(ReqUpdateWorkingHourSchmHObj request);
    }
}
