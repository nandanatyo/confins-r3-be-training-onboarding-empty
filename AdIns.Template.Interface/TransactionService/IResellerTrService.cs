using AdIns.Template.DTO.Request.Reseller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IResellerTrService
    {
        Task AddReseller(ReqAddResellerObj req);
    }
}
