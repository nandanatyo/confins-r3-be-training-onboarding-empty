using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Template.DTO.request.general;
using AdIns.Template.DTO.response.employee;
using AdIns.Template.DTO.response.office;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOfficeTrObService
    {
        Task<ResEmployeeByOfficeListObj> GetEmployeeByOfficeCode(ReqByCodeObj req);
        Task<ResOfficeListObj> GetChildOfficeByParentCode(ReqByCodeObj req);
        Task<ResOfficeListObj> GetAllParentOffice();
        Task<string> GenerateOfficeCode();

        Task<ResOfficeDetailObj> GetOfficeDetail(ReqByCodeObj req);
    }
}