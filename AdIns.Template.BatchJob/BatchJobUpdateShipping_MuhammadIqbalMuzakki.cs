using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.Interface.TransactionService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BatchJob
{
    public class BatchJobUpdateShipping_MuhammadIqbalMuzakki : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobUpdateShipping_MuhammadIqbalMuzakki(IShippingTrService iShippingTrService)
        {
            JobCode = "JobUpdateShipping_MuhammadIqbalMuzakki";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Masuk Job Update Shipping Muhammad Iqbal Muzakki");
            JobResultInfo ret = new JobResultInfo();

            try
            {
                string shippingStatFromParam = context.Parameters
                                                    .Where(x => x.ParamKey == "ShippingStat")
                                                    .Select(y => y.ParamValue).FirstOrDefault();

                Console.WriteLine($"Param shipping status: {shippingStatFromParam}");

                iShippingTrService.UpdateShippingStats(shippingStatFromParam).Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Job Update Shipping Muhammad Iqbal Muzakki");
                ret.ResultNote = ex.Message;
                throw new AdInsCustomException(ex.Message);
            }

            Console.WriteLine("Success Job Update Shipping Muhammad Iqbal Muzakki");
            return ret;
        }
    }
}
