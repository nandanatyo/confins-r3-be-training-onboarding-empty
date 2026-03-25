using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Template.DTO.response.family;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IFamilyTrObService
    {
        Task<ResRefFamilyRelationListObj> GetAllRefFamilyRelation();
    }
}