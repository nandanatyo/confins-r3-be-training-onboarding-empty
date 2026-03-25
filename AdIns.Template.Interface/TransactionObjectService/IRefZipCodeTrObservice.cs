using AdIns.Template.DTO.Res.RefZipCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefZipCodeTrObservice
    {
        public Task<ResListRefZipcodeObj> GetAllRefZipCodes();
    }
}
