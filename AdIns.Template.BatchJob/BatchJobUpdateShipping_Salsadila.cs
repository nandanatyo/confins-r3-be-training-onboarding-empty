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
    public class BatchJobUpdateShipping_Salsadila : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobUpdateShipping_Salsadila(IShippingTrService iShippingTrService)
        {
            JobCode = "JobUpdateShipping_Salsadila";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Masuk JobUpdateShipping_Salsadila");
            JobResultInfo resp = new JobResultInfo();

            try
            {
                Console.WriteLine("Masuk proses JobUpdateShipping_Salsadila");
                string shippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault();

                Console.WriteLine($"{shippingStatFromParam}");

                iShippingTrService.UpdateShippingStats(shippingStatFromParam).Wait();

                resp.ResultNote = "Success proses JobUpdateShipping_Salsadila";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Masuk catch JobUpdateShipping_Salsadila");
                resp.ResultNote = ex.Message;
                throw;
            }
            Console.WriteLine("Done JobUpdateShipping_Salsadila");
            return resp;
        }
    }
}
