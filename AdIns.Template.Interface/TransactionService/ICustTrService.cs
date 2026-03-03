using System;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Customer;

namespace AdIns.Template.Interface.TransactionService
{
	public interface ICustTrService
	{
		Task<Cust> AddCustAndCustAddr(ReqCustAndListCustAddrObj reqAddCustAndListCustAddrObj);
	}
}

