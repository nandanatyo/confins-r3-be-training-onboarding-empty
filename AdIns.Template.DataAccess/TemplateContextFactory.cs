using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace AdIns.Template.DataAccess.Context
{
    public class TemplateContextFactory
        : IDesignTimeDbContextFactory<TemplateContext>
    {
        public TemplateContext CreateDbContext(string[] args)
        {
            // Get absolute path of API project
            var apiPath = Path.GetFullPath(
                Path.Combine(Directory.GetCurrentDirectory(), "../AdIns.Template.API"));

            var configuration = new ConfigurationBuilder()
                .SetBasePath(apiPath)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var connectionString = configuration["ConnectionStrings:PostgreSql:SQLConnSPPostgreSQL"];

            var optionsBuilder = new DbContextOptionsBuilder<TemplateContext>();
            optionsBuilder.UseNpgsql(connectionString);

            return new TemplateContext(optionsBuilder.Options);
        }
    }
}