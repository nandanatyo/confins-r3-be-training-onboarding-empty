using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefZipcode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRefZipcodeTrService
    {
        Task AddRefZipcode(ReqAddRefZipcodeObj req);
        Task DeleteRefZipcodeById(ReqByIdObj req);
        Task DeleteRefZipcodeByZipcode(ReqByCodeObj req);
    }
}
