using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.OfficeBankAcc;
using AdIns.Template.DTO.Request.OthTrx;
using AdIns.Template.DTO.Request.RefPaymentAlloc;
using AdIns.Template.DTO.Response.OfficeBankAcc;
using AdIns.Template.DTO.Response.OthTrx;
using AdIns.Template.DTO.Response.RefPaymentAlloc;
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
    public class OthTrxTrService : BaseService, IOthTrxTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IRefPaymentAllocTrObService refPaymentAllocTrObService;
        private readonly IOfficeBankAccTrObService officeBankAccTrObService;

        public OthTrxTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor ContextAncessor, IRefPaymentAllocTrObService refPaymentAllocTrObService,
            IOfficeBankAccTrObService officeBankAccTrObService)
            : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.refPaymentAllocTrObService = refPaymentAllocTrObService;
            this.officeBankAccTrObService = officeBankAccTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResOthTrxObj> AddOtherTransaction(ReqAddOthTrxObj req)
        {
            if(req.ValueDate > DateTime.Now)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new string[] { "Value Date cannot be higher than today" });
            }
            decimal amountDetail = req.TrxDets.Select(x => x.TransactionAmount).Sum();
            if(amountDetail > req.TransactionAmount)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new string[] { "Detail amount cannot be higher than Transaction Amount" });
            }
            OfficeBankAcc account = await officeBankAccTrObService.GetOfficeBankAccEntByOfficeBankAccId(new ReqByIdObj { Id = req.OfficeBankAccountId }); ;
            if (account == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new string[] { "Office Bank Acccount" });
            };
            if(req.TransactionType != "OTH_DISB" && req.TransactionType != "OTH_RCV")
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new string[] { "Transaction Type must either disburse or receive" });
            }
            if (req.TransactionType == "OTH_DISB" && req.WayOfPayment == "CASH" && req.TransactionAmount > account.EndBalAmt)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new string[] { $"Transaction Amount cannot exceed balance {account.EndBalAmt}" });
            };
            OthTrxH header = new()
            {
                OfficeBankAccId = req.OfficeBankAccountId,
                Notes = req.Notes,
                JournalNo = "",
                OthTrxAmt = req.TransactionAmount,
                OthTrxHNo = await generateTrxNo(),
                OthTrxTypeCode = req.TransactionType,
                PostDt = DateTime.Now,
                RefCurrId = account.RefCurrId,
                RefNo = req.ReferenceNo,
                RefWopCode = req.WayOfPayment,
                ValueDt = req.ValueDate
            };
            foreach(ReqTransactionDetailObj det in req.TrxDets)
            {
                OthTrxD detail = new()
                {
                    RefOfficeId = det.OfficeId,
                    RefPaymentAllocId = det.PaymentAllocationId,
                    TrxAmt = det.TransactionAmount,
                    TrxDescr = det.Description,
                };
                header.OthTrxH_OthTrxDs.Add(detail);
            }
            if(req.TransactionType == "OTH_RCV") account.EndBalAmt += req.TransactionAmount;
            else if(req.TransactionType == "OTH_DISB") account.EndBalAmt -= req.TransactionAmount;
            try
            {
                await repository.AddAsync(header);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
            return new ResOthTrxObj
            {
                Notes = header.Notes,
                OfficeBankAccount = account.OfficeBankAccCode,
                ReferenceNo = header.RefNo,
                Total = amountDetail,
                TransactionAmount = header.OthTrxAmt,
                TransactionType = header.OthTrxTypeCode,
                ValueDate = header.ValueDt,
                WayOfPayment = header.RefWopCode,
                TransactionDetails = req.TrxDets.Select(x => new TransactionDetailObj
                {
                    Allocation = "",
                    Amount = x.TransactionAmount,
                    Description = x.Description,
                    OfficeName = ""
                }).ToList()
            };
        }

        private async Task<string> generateTrxNo()
        {
            string seqCode = "TRX";
            MasterSequence seq = await context.MasterSequence.Where(x => x.MasterSequenceCode == seqCode).FirstOrDefaultAsync();
            int seqNo = 0;
            string seqName = "Other Transaction";
            string prefix = "TRX";
            string suffix = "#";
            string delimiter = "-";
            int length = 4;
            if(seq == null)
            {
                seqNo = 1;
                seq = new MasterSequence
                {
                    Delimiter = delimiter,
                    IsMonth = 1,
                    IsYear = 1,
                    LengthNo = length,
                    Prefix = prefix,
                    Suffix = suffix,
                    SeqName = seqName,
                    SeqNo = 1,
                    MasterSequenceCode = seqCode
                };
                await context.AddAsync(seq);
            }
            else
            {
                seqName = seq.SeqName;
                seqNo = seq.SeqNo;
                prefix = seq.Prefix;
                suffix = seq.Suffix;
                delimiter = seq.Delimiter;
            }
            string month = "";
            string year = "";
            if (seq.IsMonth == 1)
            {
                month = DateTime.Now.Month.ToString("D2");
            }
            if (seq.IsYear == 1)
            {
                year = DateTime.Now.Year.ToString("D4");
            }
            string code = $"{prefix}{delimiter}{year}{month}{seqNo.ToString().PadLeft(length, '0')}{delimiter}{suffix}";
            seq.SeqNo += 1;
            try
            {
                await repository.SaveChangesAsync();
                return code;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
