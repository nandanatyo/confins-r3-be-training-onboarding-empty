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
    public class BatchJobUpdateShipping_AndreasPPS : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobUpdateShipping_AndreasPPS(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_AndreasPPS";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Masuk Job Update Shipping - " + JobCode);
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
                Console.WriteLine($"\x1b [93mAdd Shipping Failed {JobCode} - {ex.Message} \x1b ");
                throw ex;
            }

            Console.WriteLine("Done Job Update Shipping - " + JobCode);


            return result;
        }
    }
}
