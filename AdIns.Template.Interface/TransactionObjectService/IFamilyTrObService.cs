
using AdIns.Template.DataModel.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IFamilyTrObService
    {
        Task<List<RefFamilyRelation>> GetListFamilyRelation();
    }
}
