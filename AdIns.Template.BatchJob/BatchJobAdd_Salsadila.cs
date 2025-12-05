using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BatchJob
{
    public class BatchJobAdd_Salsadila : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobAdd_Salsadila(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_Salsadila";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Masuk JobAddShipping_Salsadila");
            JobResultInfo resp = new JobResultInfo();

            try
            {
                Console.WriteLine("Masuk proses JobAddShipping_Salsadila");

                long orderHIdFromParam;
                long.TryParse(context.Parameters.Where(x => x.ParamKey == "OrderHId").Select(x => x.ParamValue).FirstOrDefault(), out orderHIdFromParam);
                string custFullNameFromParam = context.Parameters.Where(x => x.ParamKey == "CustFullName").Select(x => x.ParamValue).FirstOrDefault();
                string shippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault();

                ReqAddShippingObj reqAddShippingObj = new ReqAddShippingObj()
                {
                    OrderHId = orderHIdFromParam,
                    CustFullName = custFullNameFromParam,
                    ShippingStat = shippingStatFromParam
                };
                iShippingTrService.AddShipping(reqAddShippingObj).Wait();

                resp.ResultNote = "Success proses JobAddShipping_Salsadila";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Masuk catch JobAddShipping_Salsadila");
                resp.ResultNote = ex.Message;
                throw;
            }
            Console.WriteLine("Done JobAddShipping_Salsadila");
            return resp;
        }
    }
}
