using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Template.Interface.TransactionService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BatchJob
{
    public class BatchJobAdd_AndreasPPS : IJob
    {
        public string JobCode { get; set; }
        private readonly IShippingTrService iShippingTrService;

        public BatchJobAdd_AndreasPPS(IShippingTrService iShippingTrService)
        {
            JobCode = "JobAddShipping_AndreasPPS";
            this.iShippingTrService = iShippingTrService;
        }

        public JobResultInfo Execute(JobExecutionContext context)
        {
            Console.WriteLine("Masuk Job Add Shipping : AndreasPPS");
            JobResultInfo result = new JobResultInfo();

            try
            {
                long OrderHId = long.TryParse(
                    context.Parameters
                           .Where(x => x.ParamKey == "OrderHId")
                           .Select(x => x.ParamValue).FirstOrDefault(),
                    out long OrderId
                ) ? OrderId : throw new Exception("Parameter OrderHId Not Found");

                string CustFullName = context.Parameters
                                             .Where(x => x.ParamKey == "CustFullName")
                                             .Select(x => x.ParamValue).FirstOrDefault() ?? throw new Exception("Parameter CustFullName Not Found");

                string ShippingStat = context.Parameters
                                             .Where(x => x.ParamKey == "ShippingStat")
                                             .Select(x => x.ParamValue).FirstOrDefault() ?? throw new Exception("Parameter ShippingStat Not Found");


                iShippingTrService.AddShipping(
                    request : new()
                    {
                        OrderHId = OrderHId,
                        CustFullName = CustFullName,
                        ShippingStat = ShippingStat
                    }
                ).Wait();

                Console.WriteLine("Add Shipping Success - " + JobCode);


            }
            catch (Exception ex) 
            { 
                result.ResultNote = ex.Message;
                Console.WriteLine($"\x1b [93mAdd Shipping Failed {JobCode} - {ex.Message} \x1b ");
                throw ex;
            }

            Console.WriteLine("Done Shipping Success - " + JobCode);

            return result;
        }
    }
}
