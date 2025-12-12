using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BatchJob
{
    public class BatchJobAdd_MuhammadIqbalMuzakki : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobAdd_MuhammadIqbalMuzakki(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_MuhammadIqbalMuzakki";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            JobResultInfo ret = new JobResultInfo();

            Console.WriteLine("Masuk Job Add Shipping Muhammad Iqbal Muzakki");

            try
            {
                long orderHId = long.TryParse(
                                    context.Parameters
                                    .FirstOrDefault(x => x.ParamKey == "orderHID")?.ParamValue,
                                out var parsed
                                ) ? parsed : 0;

                string custFullName = context.Parameters
                                        .Where(x => x.ParamKey == "custFullName")
                                        .Select(y => y.ParamValue).FirstOrDefault() ?? string.Empty;

                string shippingStat = context.Parameters
                                        .Where(x => x.ParamKey == "shippingStat")
                                        .Select(y => y.ParamValue).FirstOrDefault() ?? string.Empty;

                ReqAddShippingObj req = new ReqAddShippingObj()
                {
                    OrderHId = orderHId,
                    CustFullName = custFullName,
                    ShippingStat = shippingStat
                };

                iShippingTrService.AddShipping(req).Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Job Add Shipping Muhammad Iqbal Muzakki");
                ret.ResultNote = ex.Message;
                throw new AdInsCustomException(ex.Message);
            }

            Console.WriteLine("Success Job Add Shipping Muhammad Iqbal Muzakki");
            return ret;
        }
    }
}
