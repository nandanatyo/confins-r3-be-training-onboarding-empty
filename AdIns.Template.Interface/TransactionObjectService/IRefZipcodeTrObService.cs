using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Responses.RefZipcode;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefZipcodeTrObService
    {
        Task<RefZipcode> GetZipcodeById(ReqByIdObj req);
        Task<ResListRefZipcodeObj> GetAllZipcode();
    }
}
