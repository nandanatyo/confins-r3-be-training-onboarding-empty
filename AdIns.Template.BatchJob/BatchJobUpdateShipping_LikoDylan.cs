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
    public class BatchJobUpdateShipping_LikoDylan : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;
        public BatchJobUpdateShipping_LikoDylan(IShippingTrService iShippingTrService)
        {
            JobCode = "JobUpdateShipping_LikoDylan";
            this.iShippingTrService = iShippingTrService;
        }
        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Masuk JobUpdateShipping_LikoDylan");

            JobResultInfo ret = new JobResultInfo();
            try
            {
                string shippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault();

                iShippingTrService.UpdateShippingStats(shippingStatFromParam).Wait();

            }
            catch (Exception ex)
            {
                ret.ResultNote = ex.Message;
                throw new AdInsCustomException(ex.Message, CommonConstant.ERROR_MESSAGE);
            }

            Console.WriteLine("Done JobUpdateShipping_LikoDylan");
            return ret;

        }
    }
}
