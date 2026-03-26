using AdIns.Foundation.DTO.Response.RefOffice;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.DTO.Response.Office;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOfficeTrObService
    {
        Task<Office> GetOfficeById(long id);
        Task<List<Employee>> GetEmployeesByOfficeId(long officeId);
        Task<List<Employee>> GetEmployeesByIds(List<long> ids);
        Task<List<ResMainOfficeObj>> GetAllMainOffice(long? excludeId);
        Task<ResOfficeWithBranchAndEmployeeObj> GetOfficeWithBranchAndEmployeeByCode(ReqGetOfficeByOfficeCode request);
    }
}
