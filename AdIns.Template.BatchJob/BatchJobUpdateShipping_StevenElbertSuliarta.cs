using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Interface.TransactionService;

namespace AdIns.Template.BatchJob
{
    public class BatchJobUpdateShipping_StevenElbertSuliarta : IJob
    {
        private readonly IShippingTrService iShippingTrService;
        public string JobCode { get; set; }


        public BatchJobUpdateShipping_StevenElbertSuliarta(
            IShippingTrService iShippingTrService
            )
        {
            JobCode = "JobUpdateShipping_StevenElbertSuliarta";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("masuk job BatchJobUpdateShipping_StevenElbertSuliarta");
            JobResultInfo ret = new JobResultInfo();
            try
            {
                string ShippingStat = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(y => y.ParamValue).FirstOrDefault() ?? string.Empty;
                iShippingTrService.UpdateShippingStats(ShippingStat).Wait();
            }
            catch (Exception ex)
            {
                ret.ResultNote = ex.Message;
                throw new AdInsCustomException(ex.Message);
            }

            Console.WriteLine("Done Running job process BatchJobUpdateShipping_StevenElbertSuliarta");
            return ret;
            
        }
    }
}
