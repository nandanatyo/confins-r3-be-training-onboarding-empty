using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Interface.TransactionService;

namespace AdIns.Template.BatchJob
{
    public class BatchJobAdd_StevenElbertSuliarta : IJob
    {
        private readonly IShippingTrService iShippingTrService;
        public string JobCode { get; set; }


        public BatchJobAdd_StevenElbertSuliarta(
            IShippingTrService iShippingTrService

            )
        {
            JobCode = "JobAddShipping_StevenElbertSuliarta";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("masuk job JobAddShipping_StevenElbertSuliarta");
            JobResultInfo ret = new JobResultInfo();
            try
            {
                string strOrderHId = context.Parameters.Where(x => x.ParamKey == "OrderHId").Select(y => y.ParamValue).FirstOrDefault() ?? string.Empty;
                var CustFullName = context.Parameters.Where(x => x.ParamKey == "CustFullName").Select(y => y.ParamValue).FirstOrDefault();
                var ShippingStat = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(y => y.ParamValue).FirstOrDefault();
                long OrderHId = long.Parse(strOrderHId);

                iShippingTrService.AddShipping(new()
                {
                    CustFullName = CustFullName,
                    ShippingStat = ShippingStat,
                    OrderHId = OrderHId
                }).Wait();
            }
            catch (Exception ex)
            {
                ret.ResultNote = ex.Message;
                throw new AdInsCustomException(ex.Message);
            }

            Console.WriteLine("Done Running job process JobAddShipping_StevenElbertSuliarta");
            return ret;
            
        }
    }
}
