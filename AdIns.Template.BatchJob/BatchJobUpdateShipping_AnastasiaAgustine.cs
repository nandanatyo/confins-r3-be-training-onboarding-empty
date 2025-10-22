using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Template.Interface.TransactionService;

namespace AdIns.Template.BatchJob
{
    public class BatchJobUpdateShipping_AnastasiaAgustine : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService shippingTrService;
        public BatchJobUpdateShipping_AnastasiaAgustine(IShippingTrService shippingTrService)
        {
            JobCode = "JobUpdateShipping_AnastasiaAgustine";
            this.shippingTrService = shippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            JobResultInfo result = new JobResultInfo();
            Console.WriteLine("Masuk JobUpdateShipping_AnastasiaAgustine");

            try
            {
                Console.WriteLine("Masuk try");

                // logic
                string shippingStat = context.Parameters
                    .Where(x => x.ParamKey == "ShippingStat")
                    .Select(x => x.ParamValue).FirstOrDefault() ?? throw new Exception("Could not find ShippingStat in param!");

                shippingTrService.UpdateShippingStats(shippingStat);

                result.ResultNote = "Success update shipping stat";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Masuk catch - " + ex.Message);
                result.ResultNote = ex.Message;
                throw;
            }

            Console.WriteLine("Done JobUpdateShipping_AnastasiaAgustine");
            return result;
        }
    }
}
