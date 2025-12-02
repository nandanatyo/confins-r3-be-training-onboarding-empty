using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionService;

namespace AdIns.Template.BatchJob
{
    public class BatchJobUpdateShipping_HansenLimanta : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobUpdateShipping_HansenLimanta(IShippingTrService iShippingTrService)
        {
            JobCode = "JobUpdateShipping_HansenLimanta";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Start Job Update Shipping Hansen Limanta");
            JobResultInfo ret = new JobResultInfo();

            try
            {
                Console.WriteLine("Masuk ke Update Shipping Job");
                string shippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(y => y.ParamValue).FirstOrDefault();
                Console.WriteLine($"{shippingStatFromParam}");

                iShippingTrService.UpdateShippingStats(shippingStatFromParam).Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Catch Error Job Update Shipping Hansen Limanta");
                ret.ResultNote = ex.Message;
                throw new AdInsCustomException(ex.Message, CommonConstant.ERROR_MESSAGE);
            }

            Console.WriteLine("Done Job Update Shipping Hansen Limanta");
            return ret;
        }
    }
}
