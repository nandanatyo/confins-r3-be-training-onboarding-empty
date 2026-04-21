using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.RefFamilyRelation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefFamilyRelationTrObService
    {
        Task<ResRefFamilyRelationObj> GetRefFamilyRelationByFamilyRelationId(ReqByIdObj req);
        Task<ResListRefFamilyRelationObj> GetAllRefFamilyRelation();
    }
}
