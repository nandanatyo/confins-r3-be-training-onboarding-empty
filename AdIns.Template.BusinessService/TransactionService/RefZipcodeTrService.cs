using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefZipcode;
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
    public class RefZipcodeTrService : BaseService, IRefZipcodeTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IRefZipcodeTrObService iRefZipcodeTrObService;

        public RefZipcodeTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository, IRefZipcodeTrObService iRefZipcodeTrObService, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefZipcodeTrObService = iRefZipcodeTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddRefZipcode(ReqAddRefZipcodeObj req)
        {
            // Check duplicate Family Relation Name
            RefZipcode existedZipcode = await context.RefZipcode.Where(x => x.Zipcode == req.Zipcode)
                .FirstOrDefaultAsync();

            if (existedZipcode != null)
            {
                throw new AdInsCustomException(
                    ExceptionConstant.DUPL_FAMILY_RELATION_NAME,
                    new[] { req.Zipcode });
            }

            RefZipcode newRelation = new RefZipcode()
            {
                Zipcode = req.Zipcode,
                Kecamatan = req.Kecamatan,
                Kelurahan = req.Kelurahan,
                Kota = req.Kota,
                IsActive = req.IsActive,
            };

            await repository.AddAsync(newRelation);
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRefZipcodeById(ReqByIdObj req)
        {
            RefZipcode refZipcode = await context.RefZipcode
                .AsNoTracking().FirstOrDefaultAsync(x => x.RefZipcodeId == req.Id);
            if (refZipcode == null)
            {
                throw new AdInsCustomException(ExceptionConstant.REF_ZIPCODE_NOT_FOUND, new[]
                { req.Id }.ToString());
            }

            repository.Remove(refZipcode);
            await repository.SaveChangesAsync();
        }

        public async Task DeleteRefZipcodeByZipcode(ReqByCodeObj req)
        {
            RefZipcode refZipcode = await context.RefZipcode
                .AsNoTracking().FirstOrDefaultAsync(x => x.Zipcode == req.Code);
            if (refZipcode == null)
            {
                throw new AdInsCustomException(ExceptionConstant.REF_ZIPCODE_NOT_FOUND, new[]
                { req.Code });
            }

            repository.Remove(refZipcode);
            await repository.SaveChangesAsync();
        }
    }
}
