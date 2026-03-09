using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class RefAddrTrService : BaseService, IRefAddrTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IRefAddrTrObService iRefAddrTrObService;

        public RefAddrTrService(TemplateContext context, Func<BaseDbContext,IRepository> repository, IRefAddrTrObService iRefAddrTrObService,IHttpContextAccessor iHttpContextAccessor ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefAddrTrObService = iRefAddrTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditRefAddr(ReqAddEditRefAddrObj req)
        {
            ReqByIdObj reqById = new ReqByIdObj();

            //Check apakah RefAddr exist
            RefAddr refAddr = await context.RefAddr.Where(x => x.RefAddrId == req.RefAddrId).FirstOrDefaultAsync();
            if(refAddr == null)
            {
                //insert data
                RefAddr refadr = new RefAddr()
                {
                    RefAddrId = req.RefAddrId,
                    RefAddrName = req.RefAddrName,
                    RefAddrCode = req.RefAddrCode,
                };
                await repository.AddAsync(refadr);
            }
            else
            {
                refAddr.RefAddrId = req.RefAddrId;
                refAddr.RefAddrName = req.RefAddrName;
                refAddr.RefAddrCode = req.RefAddrCode;
            }
            await repository.SaveChangesAsync();

        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRefAddr(ReqByIdObj req)
        {
            RefAddr refAddr = iRefAddrTrObService.GetRefAddrByRefAddrId(req).Result;
            if(refAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.REFADDR_CODE_NOT_FOUND, new[] { Convert.ToString(req.Id) });
            }
            repository.Remove(refAddr);
            await repository.SaveChangesAsync();
        }
    }
}
