//using AdIns.Core.Service;
//using AdIns.DataAccess;
//using AdIns.Template.DataAccess.Context;
//using AdIns.Template.Interface.TransactionObjectService;
//using Microsoft.AspNetCore.Http;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace AdIns.Template.BusinessService.TransactionService
//{
//    public class OfficeTrService : BaseService, IOfficeTrObService
//    {
//        private readonly IRepository repository;
//        private readonly TemplateContext context;
//        //IProductTrObService iProductTrObService;
//        //ICustTrObService iCustTrObService;

//        public OfficeTrService(
//            TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
//            Func<BaseDbContext, IRepository> repository
//            //IProductTrObService iProductTrObService,
//            //ICustTrObService iCustTrObService
//            ) : base(iHttpContextAccessor)
//        {
//            this.context = context;
//            this.repository = repository(context);
//            //this.iProductTrObService = iProductTrObService;
//            //this.iCustTrObService = iCustTrObService;
//        }

//        //public async Task<>
//    }
//}
