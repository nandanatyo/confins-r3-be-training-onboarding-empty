using AdIns.Template.DataAccess.Context;
using AdIns.Core.Hubs;
using AdIns.Core.Service;
using AdIns.Core.Setting;
using AdIns.License;
using AdIns.Util.Setting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
//using AdIns.Template.Interface;
//using AdIns.Template.BusinessService;
using AdIns.Core.Transaction;
using Decor;
using AdIns.Template.Interface.TransactionService;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Util.Workflow;
//using AdIns.Template.DataModel.Entities;
//using AdIns.Template.Interface.TransactionObjectService;
//using AdIns.Template.BusinessService.TransactionObjectService;
//using AdIns.Template.Interface.TransactionService;
//using AdIns.Template.BusinessService.TransactionService;

namespace AdIns.Template.API
{
    /// <summary>
    /// LOS Startup
    /// </summary>
    public class Startup
    {
        public IConfiguration Configuration { get; }

        /// <summary>
        /// LOS Startup Constructor
        /// </summary>
        /// <param name="configuration"></param>
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        /// <summary>
        /// LOS Startup Configure Service
        /// </summary>
        /// <param name="services"></param>
        /// This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {

            #region Add DB Context
            string SQLConn = AppConfiguration.AppSetting["ConnectionStrings:PostgreSql:DataBasePostgreSQL"];
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            services.AddDbContext<TemplateContext, TemplateContext>(o => {
                //o.UseNpgsql(Configuration.GetConnectionString("PostgreSql:DataBasePostgreSQL"));
                o.UseLazyLoadingProxies().ConfigureWarnings(warnings => warnings.Ignore(CoreEventId.DetachedLazyLoadingWarning)).UseNpgsql(SQLConn);
            }, ServiceLifetime.Scoped);

            #endregion



            services.AddControllers();

            #region CORS

            services.AddCors(options => options.AddPolicy("CorsPolicy", builder =>
            {
                builder
                .AllowAnyHeader()
                .AllowAnyMethod()
                .WithOrigins("http://localhost:4200") //set for specific origin
                .SetIsOriginAllowed(_ => true) //all origin
                .AllowCredentials();
            }));

            #endregion CORS

            #region SignalR

            services.AddSignalR().AddHubOptions<NotificationHub>(options =>
            {
                options.EnableDetailedErrors = true;
            });

            services.AddSignalR(hubOptions =>
            {
                hubOptions.HandshakeTimeout = TimeSpan.FromMinutes(1);
            });

            #endregion SignalR

            InitializeFoundation.ConfigureFoundationStartup(services);

            services.AddControllersWithViews();
            
            // populate .NET Core services
            ConfigureBusinessService(services);
        }

        /// <summary>
        /// LOS Startup Configure app ApplicationBuilder and WebHostEnvironment
        /// </summary>
        /// <param name="app"></param>
        /// <param name="env"></param>
        /// <param name="provider"></param>
        /// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IApiVersionDescriptionProvider provider)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }


            app.UseSwagger(c =>
            {
                c.SerializeAsV2 = true;

            });

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.),
            // specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(
            options =>
            {
                    // build a swagger endpoint for each discovered API version
                for (int i = 0; i < provider.ApiVersionDescriptions.Count; i++)
                {
                    options.SwaggerEndpoint($"../swagger/{provider.ApiVersionDescriptions[i].GroupName}/swagger.json", provider.ApiVersionDescriptions[i].GroupName.ToUpperInvariant());
                }
            });

            app.UseRouting();
            app.UseCors("CorsPolicy");

            InitializeFoundation.ConfigureFoundation(app, env, provider);

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseCookiePolicy();

            bool useMigration = Convert.ToBoolean(AppConfiguration.AppSetting["ConnectionStrings:PostgreSql:EnableMigration"]);
            if (useMigration) UpdateDatabase(app);

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapHub<NotificationHub>("/notificationHub");
            });
        }

        /// <summary>
        /// This method gets called by the runtime. use this method to create Database from Context
        /// </summary>
        /// <param name="app"></param>
        private static void UpdateDatabase(IApplicationBuilder app)
        {
            using (var serviceScope = app.ApplicationServices
                .GetRequiredService<IServiceScopeFactory>()
                .CreateScope())
            {
            }
        }

        private static void ConfigureBusinessService(IServiceCollection services)
        {
            #region License
            services.AddTransient<LicenseManager>();
            #endregion
            // register your autofac modules
            // Every interface must be added, TransactionHandler if there's CUD
            #region Without TransactionHandler
            services.AddTransient<IGenericService, GenericService>();
            services.AddTransient<IRoomTrObService, RoomTrObService>();
            services.AddTransient<IRoomTypeTrObService, RoomTypeTrObService>();
            services.AddTransient<IGuestTrObService, GuestTrObService>();
            services.AddTransient<IReservationTrObService, ReservationTrObService>();
            #endregion

            #region With TransactionHandler
            services.AddTransient<IRoomTrService, RoomTrService>().AddTransient<TransactionHandler>().Decorate<IRoomTrService>();
            services.AddTransient<IRoomTypeTrService, RoomTypeTrService>().AddTransient<TransactionHandler>().Decorate<IRoomTypeTrService>();
            services.AddTransient<IGuestTrService, GuestTrService>().AddTransient<TransactionHandler>().Decorate<IGuestTrService>();
            services.AddTransient<IReservationTrService, ReservationTrService>().AddTransient<TransactionHandler>().Decorate<IReservationTrService>();
            services.AddTransient<IPaymentTrService, PaymentTrService>().AddTransient<TransactionHandler>().Decorate<IPaymentTrService>();
            services.AddTransient<IGuestDocumentCheckLogTrService, GuestDocumentCheckLogTrService>().AddTransient<TransactionHandler>().Decorate<IGuestDocumentCheckLogTrService>(); 
            services.AddTransient<IGuestRejectionTrService, GuestRejectionTrService>().AddTransient<TransactionHandler>().Decorate<IGuestRejectionTrService>();
            #endregion

            #region 

            services.AddTransient<WorkflowService>();
            services.AddTransient<NewWorkflowService>();
            #endregion
        }
    }
}
