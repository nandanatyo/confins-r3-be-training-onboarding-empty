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
    public class JobUpdateMaster : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;
        public JobUpdateMaster(IShippingTrService iShippingTrService)
        {
            JobCode = "JobUpdateShipping";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            JobResultInfo resp = new JobResultInfo();
            Console.WriteLine("Masuk JobUpdateMaster");
            try
            {
                Console.WriteLine("Masuk");
                string shippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault();
                
                Console.WriteLine($"{shippingStatFromParam}");

                iShippingTrService.UpdateShippingStats(shippingStatFromParam).Wait();
                resp.ResultNote = "Success.";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Masuk Catch");

                Console.WriteLine("EX: " + ex.ToString());
                if (ex.InnerException != null)
                {
                    Console.WriteLine("INNER: " + ex.InnerException.Message);
                    if (ex.InnerException.InnerException != null)
                    {
                        Console.WriteLine("INNER 2: " + ex.InnerException.InnerException.Message);
                    }
                }

                resp.ResultNote = ex.ToString();

                throw;
            }
            Console.WriteLine("Done JobUpdateMaster");
            return resp;
        }
    }
}
