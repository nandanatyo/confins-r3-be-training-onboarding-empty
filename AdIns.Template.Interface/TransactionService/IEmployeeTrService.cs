using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Template.DTO.request.employee;
using AdIns.Template.DataModel.Entities;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IEmployeeTrService
    {
        Task AddEditEmployee(ReqAddEditEmployeeObj req);
        Task InsertEmployeeHistory(Employee employee);
        Task ResignEmployee(AdIns.Template.DTO.request.general.ReqByIdObj req);
    }
}