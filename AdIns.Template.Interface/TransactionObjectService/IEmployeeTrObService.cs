using AdIns.Template.DataModel.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IEmployeeTrObService
    {
        Task<Employee> GetEmployeeById(long id);
        //Task<Employee> GetEmployeeByKtpNo(string ktpNo);
    }
}
