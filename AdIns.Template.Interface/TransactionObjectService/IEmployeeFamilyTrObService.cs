using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.RefFamilyRelation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request;
using AdIns.Template.DTO.Response.EmployeeFamily;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IEmployeeFamilyTrObService
    {
        Task<List<ResRefFamilyRelationObj>> GetListFamilyRelation();
        Task<List<EmployeeFamilyObj>> GetListEmployeeFamilyByEmployeeId(ReqByIdObj req);
    }
}
