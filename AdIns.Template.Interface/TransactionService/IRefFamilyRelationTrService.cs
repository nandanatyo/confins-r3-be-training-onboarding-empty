using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefFamilyRelation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRefFamilyRelationTrService
    {
        Task AddRefFamilyRelation(ReqAddRefFamilyRelationObj req);
        Task DeleteRefFamilyRelation(ReqByIdObj req);
    }
}
