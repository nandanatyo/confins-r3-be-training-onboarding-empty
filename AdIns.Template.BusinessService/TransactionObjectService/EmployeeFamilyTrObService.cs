using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.Interface.TransactionService;
using AdIns.Template.Interface.TransactionObjectService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Decor;
using AdIns.Core.Transaction;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DataModel.Entities;
using Microsoft.EntityFrameworkCore;
using AdIns.Template.DTO.Request.EmployeeFamily;
using AdIns.Template.DTO.Request.EmployeeHistory;
using AdIns.Template.DTO.Response.RefFamilyRelation;
using AdIns.Template.DTO.Response.EmployeeFamily;
using AdIns.Template.DTO.Request;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class EmployeeFamilyTrObService : BaseService, IEmployeeFamilyTrObService
    {
        private readonly TemplateContext context;

        public EmployeeFamilyTrObService(TemplateContext context,
            IHttpContextAccessor ContextAncessor)
            : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<List<EmployeeFamilyObj>> GetListEmployeeFamilyByEmployeeId(ReqByIdObj req)
        {
            List<EmployeeFamilyObj> fam = await (from ef in context.EmployeeFamily
                                                join rfr in context.RefFamilyRelation
                                                on ef.RefFamilyRelationId equals rfr.RefFamilyRelationId
                                                where ef.EmployeeId == req.Id
                                                select new EmployeeFamilyObj
                                                {
                                                    FamilyName = ef.FamilyName,
                                                    Address = ef.FamilyAddress,
                                                    PhoneNumber = ef.FamilyPhoneNumber,
                                                    FamilyRelationId = ef.RefFamilyRelationId,
                                                    FamilyRelation = rfr.FamilyRelationName
                                                }).ToListAsync();
            return fam;
        }

        public async Task<List<ResRefFamilyRelationObj>> GetListFamilyRelation()
        {
            List<ResRefFamilyRelationObj> res = await context.RefFamilyRelation.AsNoTracking()
                .Select(x => new ResRefFamilyRelationObj
                {
                    RefFamilyRelationId = x.RefFamilyRelationId,
                    FamilyRelationName = x.FamilyRelationName,
                }).ToListAsync();
            return res;
        }
    }
}
