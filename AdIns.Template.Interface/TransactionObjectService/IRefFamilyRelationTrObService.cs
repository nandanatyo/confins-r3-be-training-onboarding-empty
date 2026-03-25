using AdIns.Template.DTO.Res.FamilyRelation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefFamilyRelationTrObService
    {
        public Task<ResListRefFamilyRelationObj> GetAllRefFamilyRelations();
    }
}
