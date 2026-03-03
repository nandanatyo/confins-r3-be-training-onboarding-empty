using System;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Product;

namespace AdIns.Template.Interface.TransactionService
{
	public interface IProductTrService
	{
        Task AddProduct(ReqAddCustAndCustAddr request);
        Task EditProduct(ReqEditProductObj request);
        Task DeleteProduct(ReqDeleteProductObj request);
	}
}

