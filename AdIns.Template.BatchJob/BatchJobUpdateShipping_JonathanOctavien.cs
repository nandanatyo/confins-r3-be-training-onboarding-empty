using AdIns.Batch.Job.Interfaces;
using AdIns.Batch.Job.Models;
using AdIns.Template.Interface.TransactionService;

namespace AdIns.Template.BatchJob
{
	public class BatchJobUpdateShipping_JonathanOctavien : IJob
	{
		public string JobCode { get; set; }
		private readonly IShippingTrService iShipingTrService;

		public BatchJobUpdateShipping_JonathanOctavien(IShippingTrService iShipingTrService)
		{
			JobCode = "JobUpdateShipping_JonathanOctavien";
			this.iShipingTrService = iShipingTrService;
		}

		public JobResultInfo Execute(JobExecutionContext context)
		{
			JobResultInfo resp = new JobResultInfo();
			Console.WriteLine("Start JobUpdateShipping_JonathanOctavien");
			try
			{
				Console.WriteLine("Masuk ke Update Shipping Job");
				string shippingStatFromParam = context.Parameters.Where(x => x.ParamKey == "ShippingStat").Select(x => x.ParamValue).FirstOrDefault();

				Console.WriteLine($"{shippingStatFromParam}");
				iShipingTrService.UpdateShippingStats(shippingStatFromParam).Wait();

				resp.ResultNote = "Success";
			}
			catch (Exception ex)
			{
				Console.WriteLine("Masuk ke Catch JobUpdateShipping_JonathanOctavien: " + ex.Message);
				resp.ResultNote = ex.Message;
				throw;
			}
			Console.WriteLine("Done JobUpdateShipping_JonathanOctavien");
			return resp;
		}
	}
}
