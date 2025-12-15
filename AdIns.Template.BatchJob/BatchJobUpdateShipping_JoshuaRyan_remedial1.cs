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
    public class BatchJobUpdateShipping_JoshuaRyan_remedial1 : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobUpdateShipping_JoshuaRyan_remedial1(IShippingTrService iShippingTrService)
        {
            JobCode = "JobUpdateShipping_JoshuaRyan_remedial1";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Starting Job: JobUpdateShipping_JoshuaRyan_remedial1");

            JobResultInfo ret = new();
            try
            {
                string shippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault();


                iShippingTrService.UpdateShippingStats(shippingStatFromParam);
                ret.ResultNote = "Success";
            }
            catch (Exception ex)
            {
                ret.ResultNote = ex.Message;
                Console.WriteLine("Error Executing Job JobAddShipping_JoshuaRyan_remedial1 : " + ex.Message);
                throw new AdInsCustomException(ex.Message);
            }

            Console.WriteLine("Job Completed: JobUpdateShipping_JoshuaRyan");
            return ret;
        }
    }
}
