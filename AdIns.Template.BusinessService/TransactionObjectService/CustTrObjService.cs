using System;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
	public class CustTrObjService: BaseService, ICustTrObjService
	{
		private readonly TemplateContext context;

		public CustTrObjService (TemplateContext _context, IHttpContextAccessor _iHttpContextAccessor): base(_iHttpContextAccessor)
		{
			this.context = _context;
		}

		public async Task<Cust> GetCustByFullName(ReqByNameObj request)
		{
			Cust cust = context.Cust.Where(a => a.CustFulLname == request.Name).FirstOrDefaultAsync().Result;
			return cust;
		}
	}
}

