using AdIns.Batch.Job.Models;
using AdIns.Template.Interface.TransactionService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BatchJob
{
    public class BatchJobUpdateShipping_Shannon
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService IShippingTrService;

        public BatchJobUpdateShipping_Shannon(IShippingTrService IShippingTrService)
        {
            JobCode = "JobUpdateShipping_Shannon";
            this.IShippingTrService = IShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            JobResultInfo result = new JobResultInfo();
            try
            {
                Console.WriteLine("Masuk Ke Update Shipping Job");
                string ShippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault();
                Console.WriteLine($"{ShippingStatFromParam}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Masuk Ke Catch update Shipping");
                result.ResultNote = ex.Message;
                Console.WriteLine(ex.Message);
                throw;
            }
            Console.WriteLine("Done JobUpdateShipping");
            return result;
        }
    }
}
