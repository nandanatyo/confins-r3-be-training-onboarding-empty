using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.product;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IProductTrService
    {
        Task AddEditProduct(ReqAddEditProductObj request);
    }
}
