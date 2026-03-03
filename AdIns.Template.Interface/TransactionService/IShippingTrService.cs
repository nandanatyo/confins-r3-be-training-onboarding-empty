using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.DTO.Response.Shipping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IShippingTrService
    {
            Task<Shipping> AddShipping(ReqShippingObj req);
    }
}
