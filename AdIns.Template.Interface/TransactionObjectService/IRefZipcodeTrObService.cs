using AdIns.Template.DTO.Response.RefZipcode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefZipcodeTrObService
    {
        Task<ResAllZipcodeObj> GetAllZipcode();
    }
}
