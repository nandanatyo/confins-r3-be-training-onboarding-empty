using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request;
using AdIns.Template.DTO.Response.Office;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOfficeTrObService
    {
        //Task<ResEmployeeObj> GetEmployeeObjByEmployeeCode(ReqByCodeObj req);
        //Task<Employee> GetEmployeeByEmployeeKtpNo(ReqByCodeObj req);
        //Task<Employee> GetEmployeeEntByEmployeeCode(ReqByCodeObj req);
        Task<ResListBranchOfficeObj> GetListBranchObjByOfficeCode(ReqByCodeObj req);
    }
}
