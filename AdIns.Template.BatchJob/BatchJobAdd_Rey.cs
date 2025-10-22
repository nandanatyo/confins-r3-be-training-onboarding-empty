using AdIns.Batch.DTO;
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
    //internal class BatchJobAdd_Rey
    //{
    //}

    public class BatchJobAdd_Rey : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobAdd_Rey(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_Rey";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            JobResultInfo resp = new JobResultInfo();
            Console.WriteLine("Masuk proses JobAddShipping");
            
            try
            {
                Console.WriteLine("Masuk ke Add Shipping Job");

                string orderHIdFromParam = context.Parameters.Where(x => x.ParamKey == "orderHId").Select(x => x.ParamValue).FirstOrDefault();
                string custFullNameFromParam = context.Parameters.Where(x => x.ParamKey == "custFullName").Select(x => x.ParamValue).FirstOrDefault();
                string shippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault();

                ReqAddShippingObj reqAddShippingObj = new ReqAddShippingObj()
                {
                    OrderHId = long.Parse(orderHIdFromParam),
                    CustFullName = orderHIdFromParam,
                    ShippingStat = orderHIdFromParam
                };

                iShippingTrService.AddShipping(reqAddShippingObj).Wait();

                resp.ResultNote = "AddSuccess.";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Masuk ke Catch AddJob");
                resp.ResultNote = ex.Message;
                throw;
            }

            Console.WriteLine("Done JobAddShipping");
            return resp;
        }
    }
}
