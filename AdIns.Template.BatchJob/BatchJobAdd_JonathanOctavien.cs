using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionService;

namespace AdIns.Template.BatchJob
{
	public class BatchJobAdd_JonathanOctavien : IJob
	{
		public string JobCode { get; set; }
		private readonly IShippingTrService iShipingTrService;

		public BatchJobAdd_JonathanOctavien(IShippingTrService iShipingTrService)
		{
			JobCode = "JobAddShipping_JonathanOctavien";
			this.iShipingTrService = iShipingTrService;
		}

		public JobResultInfo Execute(JobExecutionContext context)
		{
			JobResultInfo resp = new JobResultInfo();
			Console.WriteLine("Start JobAddShipping_JonathanOctavien");
			try
			{
				Console.WriteLine("Masuk ke Add Shipping Job");
				long orderHId = Convert.ToInt64(context.Parameters.Where(x => x.ParamKey == "OrderHId").Select(x => x.ParamValue).FirstOrDefault());
				string custFullName = context.Parameters.Where(x => x.ParamKey == "CustFullName").Select(x => x.ParamValue).FirstOrDefault();
				string shippingStat = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault();

				ReqAddShippingObj req = new ReqAddShippingObj()
				{
					OrderHId = orderHId,
					CustFullName = custFullName,
					ShippingStat = shippingStat
				};
				iShipingTrService.AddShipping(req).Wait();

				resp.ResultNote = "Success";
			}
			catch (Exception ex)
			{
				Console.WriteLine("Masuk ke Catch JobAddShipping_JonathanOctavien: " + ex.Message);
				resp.ResultNote = ex.Message;
				throw;
			}
			Console.WriteLine("Done JobAddShipping_JonathanOctavien");
			return resp;
		}
	}
}
