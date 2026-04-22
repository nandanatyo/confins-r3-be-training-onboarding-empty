using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ITemplateGenericTrService
    {
        Task<string> GenerateEmployeeCode(string EmployeeCode);
        Task<string> GenerateOfficeCode(string OfficeCode);
    }
}
