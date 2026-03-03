using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.Common;
using AdIns.Foundation.DTO.Response.CustAddr;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.CustAddress;
using AdIns.Template.DTO.Request.Customer;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Http;

namespace AdIns.Template.BusinessService.TransactionService
{
	public class CustTrService: BaseService, ICustTrService
	{
		private readonly TemplateContext context;
		private readonly IRepository repository;
		private readonly ICustTrObjService iCustTrObjService;

		public CustTrService(TemplateContext _context, IHttpContextAccessor _iHttpContextAccessor, Func<BaseDbContext, IRepository> _repository, ICustTrObjService _iCustTrObjService): base(_iHttpContextAccessor)
		{
			this.context = _context;
			this.repository = _repository(context);
			this.iCustTrObjService = _iCustTrObjService;
		}

		public async Task<Cust> AddCustAndCustAddr(ReqCustAndListCustAddrObj request)
		{
			// Validasi customer
			ReqByNameObj reqByNameObj = new ReqByNameObj()
			{
				Name = request.CustFullName
			};

			// Load exisitng cust
			Cust existingCustomer = iCustTrObjService.GetCustByFullName(reqByNameObj).Result;
			if (existingCustomer != null)
			{
				throw new AdInsCustomException(ExceptionConstant.DUPLICATE_NAME);
			}

			// Validasi list customer address
			if (request.ListCustAddrObj == null || request.ListCustAddrObj.reqListCustAddrObj == null)
			{
				throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "ListCustAddress or ListCustAddr is null" });
			}

			// Pembuatan entity
			Cust newCust = new Cust()
			{
				CustFulLname = request.CustFullName,
				Dob = request.Dob,
				BankName = request.BankName,
				BankBranch = request.BankBranch,
				BankAccountNo = request.BankAccountNo,
				IdNo = request.IdNo,
				Gender = request.Gender,
				IsMarried = request.IsMarried,
				RefIdentityTypeId = request.RefIdentityTypeId
			};

			List<ReqCustAddrObj> listReq = request.ListCustAddrObj.reqListCustAddrObj;

			try
			{
                foreach (ReqCustAddrObj req in listReq)
                {
                    CustAddr newCustAddr = new CustAddr()
                    {
                        RefAddrId = req.RefAddressId,
                        AddrName = req.Address
                    };
                    newCust.CustAddress.Add(newCustAddr);
                }
            } catch (Exception e)
			{
                throw new Exception(e.InnerException.Message ?? e.Message);
            }

			try
			{
				await repository.AddAsync(newCust);
				await repository.SaveChangesAsync();
				return newCust;
			} catch (Exception e)
			{
				throw new Exception(e.InnerException.Message?? e.Message);
			}
		}
	}
}

