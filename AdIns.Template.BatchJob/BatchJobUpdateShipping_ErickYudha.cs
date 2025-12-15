using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BatchJob
{
    public class BatchJobUpdateShipping_ErickYudha : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobUpdateShipping_ErickYudha(IShippingTrService iShippingTrService)
        {
            JobCode = "JobUpdateShipping_ErickYudha";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            var resp = new JobResultInfo();
            Console.WriteLine("JobUpdateShipping_ErickYudha > Job Started");

            try
            {
                Console.WriteLine("JobUpdateShipping_ErickYudha > Retrieving Parameters...");
                Dictionary<string, string> parameters = context.Parameters
                    .ToDictionary(p => p.ParamKey, p => p.ParamValue, StringComparer.OrdinalIgnoreCase);

                parameters.TryGetValue("ShippingStat", out string shippingStat);

                Console.WriteLine("JobUpdateShipping_ErickYudha > Updating Shipping Record Stat...");

                iShippingTrService.UpdateShippingStats(shippingStat).Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"JobUpdateShipping_ErickYudha > Error Occurred: {ex.Message}");
                resp.ResultNote = ex.Message;
                throw;
            }

            Console.WriteLine("JobUpdateShipping_ErickYudha > Job Ended");
            return resp;
        }

    }
}
