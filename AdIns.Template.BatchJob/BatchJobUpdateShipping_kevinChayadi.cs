using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Batch.Job.Models;
using AdIns.Template.Interface.TransactionService;

namespace AdIns.Template.BatchJob
{
    public class BatchJobUpdateShipping_kevinChayadi
    {
        public string JobCode { get; set; }

        private readonly IShippingTrService iShippingTrService;

        public BatchJobUpdateShipping_kevinChayadi(IShippingTrService iShippingTrService)
        {
            JobCode = "JobUpdateShipping_KevinChayadi";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            JobResultInfo res = new JobResultInfo();
            try
            {
                Console.WriteLine("start job");

                string shippingStat = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault();

                iShippingTrService.UpdateShippingStats(shippingStat);

                Console.WriteLine("success");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Catch session");

                res.ResultNote = ex.Message;

            }

            Console.WriteLine("Job Ended");

            return res;
        }
    }
}
