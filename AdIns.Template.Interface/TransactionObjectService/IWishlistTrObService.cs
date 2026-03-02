using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response;
using AdIns.Template.DTO.Response.Order;
using AdIns.Template.DTO.Response.Order.OrderD;
using AdIns.Template.DTO.Response.RefAddr;
using AdIns.Template.DTO.Response.Wishlist;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IWishlistTrObService
    {
        Task<ResWishlistListObj> GetListWishlistByCustId(ReqByIdObj req);
        Task<Wishlist> GetWishlistById(ReqByIdObj req);
    }
}
