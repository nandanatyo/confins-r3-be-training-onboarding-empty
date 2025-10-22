using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BatchJob
{
    public class BatchJobUpdateShipping_MatthewWs : IJob
    {
        #region IJob, Public & Private Members
        public string JobCode { get; set; }
        public string ShippingStat { get; set; }

        private readonly IShippingTrService shippingTrService;
        #endregion

        #region Constructor
        public BatchJobUpdateShipping_MatthewWs(IShippingTrService iShippingTrService)
        {
            this.JobCode = "JobUpdateShipping_MatthewWs";
            this.shippingTrService = iShippingTrService;
        }
        #endregion

        #region IJob Method
        public JobResultInfo Execute(JobExecutionContext context)
        {
            JobResultInfo ret = new JobResultInfo();
            try
            {
                Console.WriteLine("Masuk ke Update Shipping Job");

                ShippingStat = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(y => y.ParamValue).FirstOrDefault();
                Console.WriteLine("Param shippingStat : {0}",ShippingStat);

                shippingTrService.UpdateShippingStats(ShippingStat).Wait();

                ret.ResultNote = "Success";

            }
            catch (Exception ex)
            {
                ret.ResultNote = ex.Message;
                throw new AdInsCustomException(ex.Message);
            }
            Console.WriteLine("Selesai Update Shipping Job");
            return ret;

        }
        #endregion
    }
}
