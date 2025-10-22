using AdIns.Batch.Job.Models;
using AdIns.Template.Interface.TransactionService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BatchJob
{
    public class BatchJobUpdateShipping_Gregorio
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobUpdateShipping_Gregorio(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_Gregorio";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Masuk Job Update Shipping");
            JobResultInfo result = new JobResultInfo();

            try
            {
                string ShippingStat = context.Parameters
                                             .Where(x => x.ParamKey == "ShippingStat")
                                             .Select(x => x.ParamValue).FirstOrDefault() ?? throw new Exception("Parameter ShippingStat Not Found");

                iShippingTrService.UpdateShippingStats(ShippingStat).Wait();
                Console.WriteLine("Update Shipping Success - " + JobCode);

            }
            catch (Exception ex)
            {
                result.ResultNote = ex.Message;
                Console.WriteLine("Shipping Failed");
                throw ex;
            }
            Console.WriteLine("Job Update Shipping Done");
            return result;
        }
    }
}
