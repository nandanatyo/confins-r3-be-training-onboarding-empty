using AdIns.Template.DTO.Request.product;
using AdIns.Template.DTO.Response.product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IProductTrService
    {
        Task AddEditProduct(ReqAddEditProductObj req);
    }
}
