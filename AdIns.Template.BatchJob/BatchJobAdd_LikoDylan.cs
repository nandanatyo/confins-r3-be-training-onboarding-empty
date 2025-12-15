using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BatchJob
{
    public class BatchJobAdd_LikoDylan : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;
        public BatchJobAdd_LikoDylan(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_LikoDylan";
            this.iShippingTrService = iShippingTrService;
        }
        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Masuk JobAddShipping_LikoDylan");

            JobResultInfo ret = new JobResultInfo();
            try
            {
                var orderHIdStr = context.Parameters
                  .Where(x => x.ParamKey == "OrderHId")
                  .Select(y => y.ParamValue)
                  .FirstOrDefault();

                long orderHId;
                long.TryParse(orderHIdStr, out orderHId);

                ReqAddShippingObj req = new ReqAddShippingObj()
                {
                    OrderHId = orderHId,
                    CustFullName = context.Parameters.Where(x => x.ParamKey == "CustFullName").Select(y => y.ParamValue).FirstOrDefault(),
                    ShippingStat = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(y => y.ParamValue).FirstOrDefault(),
                };
                iShippingTrService.AddShipping(req).Wait();

            }
            catch (Exception ex)
            {
                ret.ResultNote = ex.Message;
                throw new AdInsCustomException(ex.Message, CommonConstant.ERROR_MESSAGE);
            }

            Console.WriteLine("Done JobAddShipping_LikoDylan");
            return ret;

        }
    }
}
