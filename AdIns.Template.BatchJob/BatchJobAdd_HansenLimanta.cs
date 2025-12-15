using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionService;

namespace AdIns.Template.BatchJob
{
    public class BatchJobAdd_HansenLimanta : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobAdd_HansenLimanta(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_HansenLimanta";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Start Job Add Shipping Hansen Limanta");
            JobResultInfo ret = new JobResultInfo();

            try
            {
                long orderHId = long.Parse(context.Parameters.Where(x => x.ParamKey == "orderHId").Select(y => y.ParamValue).FirstOrDefault() ?? string.Empty);
                string custFullName = context.Parameters.Where(x => x.ParamKey == "custFullName").Select(y => y.ParamValue).FirstOrDefault() ?? string.Empty;
                string shippingStat = context.Parameters.Where(x => x.ParamKey == "shippingStat").Select(y => y.ParamValue).FirstOrDefault() ?? string.Empty;

                ReqAddShippingObj req = new ReqAddShippingObj();
                req.OrderHId = orderHId;
                req.CustFullName = custFullName;
                req.ShippingStat = shippingStat;

                iShippingTrService.AddShipping(req).Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Catch Error Job Add Shipping Hansen Limanta");
                ret.ResultNote = ex.Message;
                throw new AdInsCustomException(ex.Message, CommonConstant.ERROR_MESSAGE);
            }

            Console.WriteLine("Done Job Add Shipping Hansen Limanta");
            return ret;
        }
    }
}
