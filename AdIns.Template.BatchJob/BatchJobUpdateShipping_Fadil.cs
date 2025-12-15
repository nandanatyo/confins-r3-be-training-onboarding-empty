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
    public class BatchJobUpdateShipping_Fadil
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobUpdateShipping_Fadil(IShippingTrService iShippingTrService)
        {
            JobCode = "JobUpdateShipping_Fadil";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            JobResultInfo resp = new JobResultInfo();
            Console.WriteLine("Start Executing Job : " + JobCode);
            try
            {
                Console.WriteLine("Try Executing Job");
                string shippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(y => y.ParamValue).FirstOrDefault();
                Console.WriteLine($"{shippingStatFromParam}");
                iShippingTrService.UpdateShippingStats(shippingStatFromParam).Wait();
                resp.ResultNote = "Success Add Shipping";
                Console.WriteLine("Finish Executing Job");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error On Executing Job : " + ex.Message);
                resp.ResultNote = ex.Message;
                throw;
            }
            return resp;
        }
    }
}
