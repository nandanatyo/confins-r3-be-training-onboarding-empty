using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionService;

namespace AdIns.Template.BatchJob
{
    public class JobUpdateShipping_VeniciaSetiani: IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;


        public JobUpdateShipping_VeniciaSetiani(IShippingTrService iShippingTrService)
        {
            JobCode = "JobUpdateShipping_VeniciaSetiani";
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Masuk Job Update Shipping");

            JobResultInfo ret = new();
            try
            {
                 string? shippingStat = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(y => y.ParamValue).FirstOrDefault();

                 iShippingTrService.UpdateShippingStats(shippingStat).Wait();
            }
            catch (Exception ex)
            {
                ret.ResultNote = ex.Message;
                throw new AdInsCustomException(ex.Message, "999");
            }
            Console.WriteLine("Done Job Add Shipping");
            return ret;
        }

    }

}
