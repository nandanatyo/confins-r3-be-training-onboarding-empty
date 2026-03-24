using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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
        Task<RefZipcode> GetRefZipcodeById(ReqByIdObj req);
        Task<ResListRefZipcodeObj> GetAllRefZipcodes();
    }
}
