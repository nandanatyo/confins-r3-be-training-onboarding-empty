using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BatchJob
{
    //internal class BatchJobUpdateShipping_Rey
    //{
    //}
    public class BatchJobUpdateShipping_Rey : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobUpdateShipping_Rey(IShippingTrService iShippingTrService)
        {
            JobCode = "JobUpdateShipping_Rey";
            this.iShippingTrService = iShippingTrService;
        }
        
        public JobResultInfo Execute(JobExecutionContext context)
        {

            JobResultInfo resp= new JobResultInfo();
            Console.WriteLine("Masuk proses JobUpdateShipping");

            try
            {
                Console.WriteLine("Masuk ke Update Shipping Job");

                string shippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault();

                iShippingTrService.UpdateShippingStats(shippingStatFromParam).Wait();
                Console.WriteLine($"{shippingStatFromParam}");

                resp.ResultNote = "UpdateSuccess.";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Masuk ke Catch Update");
                resp.ResultNote = ex.Message;
                throw;
            }

            Console.WriteLine("Done JobUpdateShipping");
            return resp;
        }
    }
}