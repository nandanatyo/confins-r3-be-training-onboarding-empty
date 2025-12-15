using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.Interface.TransactionService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BatchJob
{
    public class BatchJobUpdateShipping_Tristan : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobUpdateShipping_Tristan(IShippingTrService iShippingTrService)
        {
            JobCode = "JobUpdateShipping_Tristan";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Start Job Update Shipping Tristan");
            JobResultInfo res = new JobResultInfo();
            try
            {
                Console.WriteLine("Masuk ke Update Shipping Job");
                string shippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(y => y.ParamValue).FirstOrDefault();
                Console.WriteLine($"{shippingStatFromParam}");

                iShippingTrService.UpdateShippingStats(shippingStatFromParam).Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Update Shipping Tristan:");
                res.ResultNote = ex.Message;
                throw new AdInsCustomException(ex.Message, CommonConstant.ERROR_MESSAGE);
            }
            Console.WriteLine("Done Job Update Shipping Tristan");
            return res;
        }
    }
}
