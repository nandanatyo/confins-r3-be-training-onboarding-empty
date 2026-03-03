using System;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
	public class ProductTrObjService: BaseService, IProductTrObjService
	{
		private readonly TemplateContext context;

		public ProductTrObjService(TemplateContext _context, IHttpContextAccessor _iHttpContextAccessor): base(_iHttpContextAccessor)
		{
			this.context = _context;
		}

		public async Task<ResProductObj> GetProductByName(ReqByNameObj request)
		{
			Product product = context.Product.Where(a => a.ProductName == request.Name)
				.AsNoTracking().FirstOrDefaultAsync().Result;


			ResProductObj response = new ResProductObj();

			if (product != null)
			{
                response.ProductName = product.ProductName;
                response.ProductCode = product.ProductCode;
                response.Stock = product.Stock;
                response.Price = product.Price;
                response.CategoryId = product.CategoryId;
            }

			return response;
		}

		public async Task<Product> GetProductByCode(ReqByCodeObj request)
		{
			Product response = context.Product.Where(a => a.ProductCode == request.Code)
			.FirstOrDefaultAsync().Result;

			return response;
		}

		public async Task<ResProductListObj> GetAllProducts()
		{
			ResProductListObj response = new ResProductListObj();
			response.ListProduct = (from a in context.Product
									select new ResProductObj
									{
										ProductCode = a.ProductCode,
										ProductName = a.ProductName,
										Stock = a.Stock,
										Price = a.Price,
										CategoryId = a.CategoryId
									}).ToList();
			return response;
		}

		public async Task<Product> GetProductById(ReqByIdObj request)
		{
            Product product = context.Product.Where(a => a.ProductId == request.Id)
                .AsNoTracking().FirstOrDefaultAsync().Result;

            Product response = new Product();

            if (product != null)
            {
                response.ProductName = product.ProductName;
                response.ProductCode = product.ProductCode;
                response.Stock = product.Stock;
                response.Price = product.Price;
                response.CategoryId = product.CategoryId;
            }

            return response;
        }
	}
}

