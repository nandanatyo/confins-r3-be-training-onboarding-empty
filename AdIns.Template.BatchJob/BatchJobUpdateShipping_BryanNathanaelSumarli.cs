using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Template.Interface.TransactionService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BatchJob
{
    public class BatchJobUpdateShipping_BryanNathanaelSumarli : IJob
    {
        public string JobCode { get; set; }
        private IShippingTrService iShippingTrService;

        public BatchJobUpdateShipping_BryanNathanaelSumarli(IShippingTrService iShippingTrService)
        {
            JobCode = "JobUpdateShipping_BryanNathanaelSumarli";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Masuk ke Update Shipping Job");
            JobResultInfo ret = new JobResultInfo();

            string shippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault();

            try
            {
                Console.WriteLine($"{shippingStatFromParam}");
                iShippingTrService.UpdateShippingStats(shippingStatFromParam).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw new Exception(ex.StackTrace);
            }

            Console.WriteLine("Finish Update Shipping Job");
            return ret;
        }
    }
}
