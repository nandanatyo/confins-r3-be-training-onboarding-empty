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
    public class BatchJobUpdateShipping_JoshuaRyan : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobUpdateShipping_JoshuaRyan(IShippingTrService iShippingTrService)
        {
            JobCode = "JobUpdateShipping_JoshuaRyan";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Starting Job: JobUpdateShipping_JoshuaRyan");

            JobResultInfo ret = new();
            try
            {
                string shippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault();


                iShippingTrService.UpdateShippingStats(shippingStatFromParam);
            }
            catch (Exception ex)
            {
                // Handle exceptions and return an error result
                ret.ResultNote = ex.Message;
                throw new AdInsCustomException(ex.Message);
            }

            Console.WriteLine("Job Completed: JobUpdateShipping_JoshuaRyan");
            return ret;
        }
    }
}
