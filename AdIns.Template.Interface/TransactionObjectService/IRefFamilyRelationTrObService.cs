using AdIns.Template.DTO.Response.FamilyRelation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefFamilyRelationService
    {
        Task<List<ResRefFamilyRelationObj>> GetAll();
    }
}
