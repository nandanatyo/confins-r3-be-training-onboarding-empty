using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Interface.TransactionService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BatchJob
{
    public class BatchJobUpdate_MichaelRichardo : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;


        public BatchJobUpdate_MichaelRichardo(
            IShippingTrService iShippingTrService
            )
        {
            JobCode = "JobUpdateShipping_MichaelRichardo";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Masuk Job Update Shipping Michael Richardo");

            JobResultInfo res = new();
            try
            {
                string? shippingStat = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(y => y.ParamValue).FirstOrDefault();

                Console.WriteLine("Update Shipping Stat");
                iShippingTrService.UpdateShippingStats(shippingStat).Wait();
            }
            catch (Exception ex)
            {
                res.ResultNote = ex.Message;
                throw new AdInsCustomException(ex.Message, "999");
            }
            Console.WriteLine("Done Job Update Shipping Michael Richardo");

            return res;
        }
    }
}
