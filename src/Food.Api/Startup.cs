using System.Text.Json;
using System.Text.Json.Serialization;
using Food.Api.Filters;
using Food.Api.Middlewares;
using Food.Application;
using Food.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace Food.Api
{
    public class Startup(IConfiguration configuration)
    {
        public IConfiguration Configuration { get; } = configuration;

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddOpenApi();

            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });

            services.AddControllers(options =>
                {
                    options.Filters.Add<ValidateModelActionFilter>();
                })
                .AddJsonOptions(jsonOptions =>
                {
                    jsonOptions.JsonSerializerOptions.Converters.Add(
                        new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false)
                    );
                });

            // Register application services here
            services.AddApplication();
            services.AddInfrastructure();
        }

        public void Configure(WebApplication app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.MapOpenApi();
                app.UseReDoc(options =>
                {
                    options.DocumentTitle = "Workout API Docs";
                    options.SpecUrl = "/openapi/v1.json";
                });
            }

            app.UseHttpsRedirection();

            app.UseMiddleware<ExceptionMiddleware>();

            app.MapControllers();
        }
    }
}
