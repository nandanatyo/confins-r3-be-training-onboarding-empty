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
    public class BatchJobUpdateShipping_Steven : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobUpdateShipping_Steven(IShippingTrService iShippingTrService)
        {
            JobCode = "JobUpdateShipping_Steven";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            JobResultInfo resp = new JobResultInfo();
            Console.WriteLine("Masuk JobUpdateShipping_Steven");
            try
            {
                Console.WriteLine("Masuk proses JobUpdateShipping_Steven");
                string shippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault();

                Console.WriteLine($"{shippingStatFromParam}");
                iShippingTrService.UpdateShippingStats(shippingStatFromParam).Wait();

                resp.ResultNote = "Success proses JobUpdateShipping_Steven";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Masuk catch JobUpdateShipping_Steven");
                resp.ResultNote = ex.Message;
                throw;
            }
            Console.WriteLine("Done JobUpdateShipping_Steven");
            return resp;
        }
    }
}
