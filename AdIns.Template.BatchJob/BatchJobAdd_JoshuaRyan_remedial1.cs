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
    public class BatchJobAdd_JoshuaRyan_remedial1 : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobAdd_JoshuaRyan_remedial1(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_JoshuaRyan_remedial1";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Starting job JobAddShipping_JoshuaRyan_remedial1");

            JobResultInfo ret = new();
            try
            {
                string orderHIdFromParam = context.Parameters.Where(x => x.ParamKey == "orderHId").Select(x => x.ParamValue).FirstOrDefault() ?? throw new Exception("Parameter orderHId Not Found");
                string custFullNameFromParam = context.Parameters.Where(x => x.ParamKey == "custFullName").Select(x => x.ParamValue).FirstOrDefault() ?? throw new Exception("Parameter custFullName Not Found");
                string shippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "shippingStat").Select(x => x.ParamValue).FirstOrDefault() ?? throw new Exception("Parameter shippingStat Not Found");

                ReqAddShippingObj addShippingObj = new ReqAddShippingObj()
                {
                    OrderHId = int.Parse(orderHIdFromParam),
                    CustFullName = custFullNameFromParam,
                    ShippingStat = shippingStatFromParam
                };

                iShippingTrService.AddOrderShipping(addShippingObj).Wait();

                ret.ResultNote = "Success";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Batch Job JobAddShipping_JoshuaRyan_remedial1 returned error" + ex.Message);
                ret.ResultNote = ex.Message;
                throw new AdInsCustomException(ex.Message);
            }

            Console.WriteLine("COMPLETED Batch Job JobAddShipping_JoshuaRyan_remedial1");

            return ret;
        }
    }
}
