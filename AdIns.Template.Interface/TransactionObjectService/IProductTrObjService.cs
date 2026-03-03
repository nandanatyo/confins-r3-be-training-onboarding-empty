using System;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Product;

namespace AdIns.Template.Interface.TransactionObjectService
{
	public interface IProductTrObjService
	{
		Task<ResProductObj> GetProductByName(ReqByNameObj request);
		Task<Product> GetProductByCode(ReqByCodeObj request);
		Task<ResProductListObj> GetAllProducts();
		Task<Product> GetProductById(ReqByIdObj request);
	}
}

