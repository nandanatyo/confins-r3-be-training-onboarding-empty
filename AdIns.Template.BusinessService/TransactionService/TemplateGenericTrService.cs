using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class TemplateGenericTrService : BaseService, ITemplateGenericTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public TemplateGenericTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        public async Task<string> GenerateEmployeeCode(string EmployeeCode)
        {
            try
            {
                // Employee Code prefix+todaydate+4digitsequence
                // EMP2604010001
                string todayDate = DateTime.Now.ToString("ddMMyy");
                string empCodePrefix = EmployeeCode;

                var ms = await context.MasterSequence.Where(x => x.MasterSeqCode == EmployeeCode).FirstOrDefaultAsync();

                int nextSeq;
                if (ms == null)
                {
                    nextSeq = 1;
                    ms = new MasterSequence
                    {
                        MasterSeqCode = EmployeeCode,
                        SequenceName = EmployeeCode,
                        SeqNo = nextSeq,
                    };
                    await context.MasterSequence.AddAsync(ms);
                }
                else
                {
                    nextSeq = ms.SeqNo;
                }

                string generatedSeqNo = $"{empCodePrefix}{todayDate}{nextSeq:D4}";

                ms.SeqNo = ms.SeqNo + 1;
                await repository.SaveChangesAsync();

                return generatedSeqNo;
            }
            catch (Exception ex)
            {
                throw new AdInsCustomException(ExceptionConstant.CAN_NOT_GENERATE_SEQ_NO, new[]
                { EmployeeCode });
            }
        }

        public async Task<string> GenerateOfficeCode(string OfficeCode)
        {
            try
            {
                // Employee Code prefix+todaydate+4digitsequence
                // OFF2604010001
                string todayDate = DateTime.Now.ToString("ddMMyy");
                string offCodePrefix = OfficeCode;

                var ms = await context.MasterSequence.Where(x => x.MasterSeqCode == OfficeCode).FirstOrDefaultAsync();

                int nextSeq;
                if (ms == null)
                {
                    nextSeq = 1;
                    ms = new MasterSequence
                    {
                        MasterSeqCode = OfficeCode,
                        SequenceName = OfficeCode,
                        SeqNo = nextSeq,
                    };
                    await context.MasterSequence.AddAsync(ms);
                }
                else
                {
                    nextSeq = ms.SeqNo;
                }

                string generatedSeqNo = $"{offCodePrefix}{todayDate}{nextSeq:D4}";

                ms.SeqNo = ms.SeqNo + 1;
                await repository.SaveChangesAsync();

                return generatedSeqNo;
            }
            catch (Exception ex)
            {
                throw new AdInsCustomException(ExceptionConstant.CAN_NOT_GENERATE_SEQ_NO, new[]
                { OfficeCode });
            }
        }
    }
}
