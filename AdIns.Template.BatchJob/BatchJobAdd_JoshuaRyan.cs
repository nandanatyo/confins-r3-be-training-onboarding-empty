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
    public class BatchJobAdd_JoshuaRyan : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;
        
        public BatchJobAdd_JoshuaRyan(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_JoshuaRyan";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Starting Job: JobAddShipping_JoshuaRyan");

            JobResultInfo ret = new();
            try
            {
                string orderHIdFromParam = context.Parameters.Where(x => x.ParamKey == "OrderHId").Select(x => x.ParamValue).FirstOrDefault() ?? throw new Exception("Parameter OrderHId Not Found");
                string custFullNameFromParam = context.Parameters.Where(x => x.ParamKey == "CustFullName").Select(x => x.ParamValue).FirstOrDefault() ?? throw new Exception("Parameter custFullName Not Found");
                string shippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault() ?? throw new Exception("Parameter ShippingStat Not Found");

                if (orderHIdFromParam == null)
                {

                }
                ;

                ReqAddShippingObj addShippingObj = new ReqAddShippingObj()
                {
                    OrderHId = int.Parse(orderHIdFromParam),
                    CustFullName = custFullNameFromParam,
                    ShippingStat = shippingStatFromParam
                };

                iShippingTrService.AddOrderShipping(addShippingObj).Wait();
            }
            catch (Exception ex)
            {
                // Handle exceptions and return an error result
                ret.ResultNote = ex.Message;
                throw new AdInsCustomException(ex.Message);
            }

            Console.WriteLine("Job Completed: JobAddShipping_JoshuaRyan");
            return ret;
        }
    }
}
