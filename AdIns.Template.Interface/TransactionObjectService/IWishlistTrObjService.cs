using System;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;

namespace AdIns.Template.Interface.TransactionObjectService
{
	public interface IWishlistTrObjService
	{
		Task<Wishlist> GetWishlistById(ReqByIdObj request);
	}
}

