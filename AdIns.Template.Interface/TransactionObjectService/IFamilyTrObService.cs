
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.Family;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IFamilyTrObService
    {
        Task<List<ResRefFamilyRelationObj>> GetAllFamilyRelations();
    }
}
