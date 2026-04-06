using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.OthTrx;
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
    public class OthTrxTrService: BaseService, IOthTrxTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private IOfficeBankAccountTrObService iOfficeBankAccountTrObService;
        private readonly IRefCurrTrObService iRefCurrTrObService;

        public OthTrxTrService(TemplateContext context,
            Func<BaseDbContext, IRepository> repository,
            IOfficeBankAccountTrObService officeBankAccountTrObService,
            IRefCurrTrObService refCurrTrObService,
            IHttpContextAccessor httpContextAccessor): base(httpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iOfficeBankAccountTrObService = officeBankAccountTrObService;
            this.iRefCurrTrObService = refCurrTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddOthTrxH(ReqAddOthTrxHObj request)
        {
            DateTime currDay = DateTime.Now;
            if(request.ValueDate < currDay)
            {
                throw new AdInsCustomException(ExceptionConstant.INVALID_DATE);
            }
            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                Id = request.OfficeBankAccId
            };
            OthTrxH othTrxH = new OthTrxH()
            {
                OthTrxTypeCode = request.OthTrxTypeCode,
                PostDate = currDay,
                ValueDate = request.ValueDate,
                OfficeBankAccId = request.OfficeBankAccId,
                OthTrxAmt = request.OthTrxAmt,
                RefNo = request.RefNo,
                Notes = request.Notes,
                RefWopCode = request.RefWopCode,
                OthTrxHNo = GenerateOthTrxNo().Result,
                RefCurrId = iRefCurrTrObService.GetCurrIdByOfficeBankAccount(reqByIdObj).Result,
            };

            try
            {
                await repository.AddAsync(othTrxH);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddOthTrxD(ReqAddListOthTrxDObj request)
        {
            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                Id = request.OfficeBankAccId
            };
            OfficeBankAcc acc = await iOfficeBankAccountTrObService.GetOfficeBankAccEntById(reqByIdObj);
            decimal ttlAmt = 0;

            try
            {
                foreach (ReqAddOthTrxDObj i in request.ListOthTrxD)
                {
                    OthTrxD othTrxD = new OthTrxD()
                    {
                        OthTrxHId = request.OthTrxHId,
                        RefPaymentAllocId = i.RefPaymentAllocId,
                        RefOfficeId = i.RefOfficeId,
                        TrxAmt = i.TrxAmt,
                        TrxDescr = i.TrxDescr,
                    };
                    ttlAmt += i.TrxAmt;
                    await repository.AddAsync(othTrxD);
                }

                if(ttlAmt > request.OthTrxAmt)
                {
                    throw new AdInsCustomException(ExceptionConstant.INVALID_AMOUNT);
                }

                if(request.OthTrxTypeCode == "%Receive%")
                {
                    acc.EndBalAmt += request.OthTrxAmt;
                }
                else if(request.OthTrxTypeCode == "%Disburse%")
                {
                    acc.EndBalAmt -= request.OthTrxAmt;
                    if(acc.EndBalAmt < 0)
                    {
                        throw new AdInsCustomException(ExceptionConstant.INVALID_AMOUNT);
                    }
                }

                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.ToString());
            }
        }

        private async Task<string> GenerateOthTrxNo()
        {
            var config = await context.MasterSequence
                .FirstOrDefaultAsync(x => x.MasterSeqCode == "TRX");

            if (config == null)
            {
                config = new MasterSequence
                {
                    MasterSeqCode = "TRX",
                    Prefix = "TRX",
                    IsYear = true,
                    IsMonth = true,
                    LengthNo = 4,
                    Delimiter = "-"
                };

                await repository.AddAsync(config);
                await repository.SaveChangesAsync();
            }

            var now = DateTime.Now;

            string year = config.IsYear
                ? now.ToString("yyyy")
                : "";

            string month = config.IsMonth
                ? now.ToString("MM")
                : "";

            string seqName = $"{config.MasterSeqCode}{year}{month}";

            var ms = await context.MasterSequence
                .FirstOrDefaultAsync(x =>
                    x.MasterSeqCode == config.MasterSeqCode &&
                    x.SeqName == seqName);

            int nextSeq;

            if (ms == null)
            {
                nextSeq = 1;

                ms = new MasterSequence
                {
                    MasterSeqCode = config.MasterSeqCode,
                    SeqName = seqName,
                    SeqNo = nextSeq
                };

                await repository.AddAsync(ms);
            }
            else
            {
                ms.SeqNo += 1;
                nextSeq = ms.SeqNo;
            }

            await repository.SaveChangesAsync();

            string seqNoFormatted = nextSeq.ToString($"D{config.LengthNo}");
            string delimiter = config.Delimiter ?? "";
            string result =
                $"{config.Prefix}" +
                $"{delimiter}" +
                $"{year}" +
                $"{month}" +
                $"{seqNoFormatted}" +
                $"{delimiter}" +
                $"{config.Suffix}";

            return result;
        }
    }
}
