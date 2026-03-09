using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class CustAddrTrService : BaseService , ICustAddrTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly ICustAddrTrObService iCustAddrTrObService;

        public CustAddrTrService(TemplateContext context, Func<BaseDbContext,IRepository> repository, ICustAddrTrObService iCustAddrTrObService, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCustAddrTrObService = iCustAddrTrObService;
        }

        public async Task DeleteCustAddr(ReqByIdObj req)
        {
            CustAddr custAddr = iCustAddrTrObService.GetCustAddrByCustAddrId(req).Result;
            if(custAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.CUST_ADDR_EMPTY);
            }
            repository.Remove(custAddr);
            await repository.SaveChangesAsync();
        }
    }
}
