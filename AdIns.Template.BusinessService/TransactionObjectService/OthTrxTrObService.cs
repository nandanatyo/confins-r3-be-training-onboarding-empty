using AdIns.Core.Service;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.OthTrx;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class OthTrxTrObService:BaseService, IOthTrxTrObService
    {
        private readonly TemplateContext context;

        public OthTrxTrObService(TemplateContext context, IHttpContextAccessor httpContextAccessor): base(httpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResOthTrxHObj> GetOthTrxHObjById(ReqByIdObj reqByIdObj)
        {
            ResOthTrxHObj result = new ResOthTrxHObj();
            result = await context.OthTrxH
                .Where(x => x.OthTrxHId == reqByIdObj.Id)
                .Select(x => new ResOthTrxHObj
                {
                    OthTrxHId = x.OthTrxHId,
                    OthTrxTypeCode = x.OthTrxTypeCode,
                    OthTrxTypeName = x.OthTrxTypeCode == "OTH_DSB" ? "Other Disburse" : "Other Receive",
                    RefWopCode = x.RefWopCode,
                    OfficeBankAccId = x.OfficeBankAccId,
                    OfficeBankAccName = x.OfficeBankAccs.OfficeBankAccName,
                    ValueDate = x.ValueDate,
                    RefNo = x.RefNo,
                    Notes  = x.Notes,
                    OthTrxAmt = x.OthTrxAmt,
                })
                .FirstOrDefaultAsync();
            return result;
        }
    }
}
