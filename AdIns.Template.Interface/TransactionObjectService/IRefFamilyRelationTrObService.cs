using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.FamilyRelation;
using AdIns.Template.DTO.Response.Reference;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefFamilyRelationTrObService
    {
        Task<ResListFamilyRelationObj> GetAllFamilyRelation();
    }
}
