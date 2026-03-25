using AdIns.DataModel.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefFamilyRelationTrObService
    {
        Task<List<KeyValueObj>> GetListKeyValueRefFamilyRelationKeyValue();
    }
}
