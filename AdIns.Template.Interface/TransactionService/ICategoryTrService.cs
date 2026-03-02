using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.OrderH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOrderHTrService
    {
        Task AddOrderH(ReqAddOrderHObj request);
    }
}
