using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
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
    public class GenericTrService : BaseService ,IGenericTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public GenericTrService(TemplateContext context, Func<BaseDbContext,IRepository> repository, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        [Decorate(typeof(TransactionHandler))]
         public async Task<string> GenerateOrderNo(string transactionCode)
        {
            try
            {
                //cth: ORD2602030001
                //Orderprefix+todaydate+sequencenumber(3 digit)
                string todayDate = DateTime.Now.ToString("ddMMyy");
                string orderPrefix = transactionCode;
                var ms = await context.MasterSequence.Where(x => x.MasterSeqCode == transactionCode).FirstOrDefaultAsync();
                int nextSeq;
                if (ms == null)
                {
                    nextSeq = 1;
                    //buat baru start dari 0
                    ms = new MasterSequence
                    {
                        MasterSeqCode = transactionCode,
                        SequenceName = transactionCode,
                        SeqNo = nextSeq
                    };
                    await context.MasterSequence.AddAsync(ms);
                }
                {
                    //menambahkan sesuai Next Sequence
                    nextSeq = ms.SeqNo;
                }

                string generatedSeqNo = $"{orderPrefix}{todayDate}{nextSeq:D3}";

                ms.SeqNo = ms.SeqNo++;
                await repository.SaveChangesAsync();

                return generatedSeqNo;

            }
            catch (Exception ex)
            {

                throw new AdInsCustomException(ExceptionConstant.CAN_NOT_GENERATE_SEQ_NO, new[] {transactionCode});

            }
        } 

    }
}
