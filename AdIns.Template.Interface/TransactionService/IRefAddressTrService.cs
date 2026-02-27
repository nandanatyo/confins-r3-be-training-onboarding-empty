using AdIns.Template.DTO.Request.refaddress;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRefAddressTrService
    {
        Task AddRefAddress(ReqAddRefAddressObj request);
    }
}
