using AdIns.Core.Hubs;
using AdIns.Core.Service;
using AdIns.Core.Setting;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.FPE.Encryption.Extensions;
using AdIns.License;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Redis;
using AdIns.Util.Setting;
using AdIns.Util.Workflow;
using Decor;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NuGet.Protocol.Core.Types;
using System;
using System.Net;
using System.Threading;

using AdIns.Template.Interface.TransactionService;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.BusinessService.TransactionObjectService;

namespace AdIns.Template.API
{
    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {

            #region Add DB Context
            string SQLConn = AppConfiguration.AppSetting["ConnectionStrings:PostgreSql:DataBasePostgreSQL"];
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            services.AddDbContext<TemplateContext, TemplateContext>(o =>
            {
                o.UseLazyLoadingProxies()
                 .ConfigureWarnings(warnings => warnings.Ignore(CoreEventId.DetachedLazyLoadingWarning))
                 .UseNpgsql(SQLConn);
            }, ServiceLifetime.Scoped);
            #endregion

            services.AddControllers();

            #region CORS
            services.AddCors(options => options.AddPolicy("CorsPolicy", builder =>
            {
                builder
                .AllowAnyHeader()
                .AllowAnyMethod()
                .SetIsOriginAllowed(_ => true)
                .AllowCredentials();
            }));
            #endregion

            #region SignalR
            services.AddSignalR().AddHubOptions<NotificationHub>(options =>
            {
                options.EnableDetailedErrors = true;
            });

            services.AddSignalR(hubOptions =>
            {
                hubOptions.HandshakeTimeout = TimeSpan.FromMinutes(1);
            });
            #endregion

            InitializeFoundation.ConfigureFoundationStartup(services);

            #region Redis
            Console.WriteLine("Mulai coba Connect ke Redis");
            bool isSuccessRedis = false;
            int redisRetryLimit = 3;

            while (!isSuccessRedis)
            {
                try
                {
                    RedisService.ConfigureRedis().Wait();
                    Console.WriteLine("Berhasil Connect");
                    isSuccessRedis = true;
                }
                catch
                {
                    if (redisRetryLimit < 1)
                    {
                        Console.WriteLine("Gak Connect ke Redis");
                    }

                    Thread.Sleep(3000);
                    redisRetryLimit--;
                }
            }
            #endregion

            services.AddControllersWithViews();
            services.AddFpeEncryption(Configuration);

            ConfigureBusinessService(services);
        }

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

            app.UseSwaggerUI(options =>
            {
                for (int i = 0; i < provider.ApiVersionDescriptions.Count; i++)
                {
                    options.SwaggerEndpoint(
                        $"../swagger/{provider.ApiVersionDescriptions[i].GroupName}/swagger.json",
                        provider.ApiVersionDescriptions[i].GroupName.ToUpperInvariant());
                }
            });

            app.UseRouting();
            app.UseCors("CorsPolicy");

            InitializeFoundation.ConfigureFoundation(app, env, provider);

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseCookiePolicy();

            bool useMigration = Convert.ToBoolean(
                AppConfiguration.AppSetting["ConnectionStrings:PostgreSql:EnableMigration"]);

            if (useMigration) UpdateDatabase(app);

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapHub<NotificationHub>("/notificationHub");
            });

            app.UseExceptionHandler(errorApp =>
            {
                errorApp.Run(async context =>
                {
                    var exceptionHandlerPathFeature =
                        context.Features.Get<IExceptionHandlerPathFeature>();

                    if (exceptionHandlerPathFeature != null)
                    {
                        var exception = exceptionHandlerPathFeature.Error;

                        Console.WriteLine("Stack trace: " + exception.StackTrace);
                        Console.WriteLine("Message: " + exception.Message);
                    }

                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    await context.Response.WriteAsync("Internal Server Error.");
                });
            });
        }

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
<<<<<<< Updated upstream

            #region With Transaction
            services.AddTransient<ICategoryTrService, CategoryTrService>()
                .AddTransient<TransactionHandler>()
                .Decorate<ICategoryTrService>();

            services.AddTransient<ICustTrService, CustTrService>()
                .AddTransient<TransactionHandler>()
                .Decorate<ICustTrService>();

            services.AddTransient<IRefAddrTrService, RefAddrTrService>()
                .AddTransient<TransactionHandler>()
                .Decorate<IRefAddrTrService>();

            services.AddTransient<IProductTrService, BusinessService.TransactionService.ProductTrService>()
                .AddTransient<TransactionHandler>()

                .Decorate<IProductTrService>();


            #endregion

            #region Without Transaction
            services.AddTransient<ICategoryTrObService, CategoryTrObService>();
            services.AddTransient<IRefAddrTrObService, RefAddrTrObService>();
            services.AddTransient<ICustTrobService, CustTrobService>();
            services.AddTransient<IProductTrObService, ProductTrObService>();
            // services.AddTransient<IProductTrObService, ProdctTrObService>();
            #endregion
=======
>>>>>>> Stashed changes

            #region WithoutTransaction
            services.AddTransient<IRoomTypeTrObService, RoomTypeTrObService>();
            services.AddTransient<IRoomTrObService, RoomTrObService>();
            #endregion

            #region WithTransaction
            services.AddTransient<IRoomTrService, RoomTrService>();
            #endregion
        }
    }
}