using System;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Wishlist;

namespace AdIns.Template.Interface.TransactionService
{
	public interface IWishlistTrService
	{
        Task AddListWishlist(ReqAddListWishlistObj request);
        Task DeleteListWishlist(ReqDeleteListWishlistObj request);
    }
}

