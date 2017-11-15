
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
//using CoreMVCApp.Models;

using MySQL.Data.EntityFrameworkCore.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using System.IO;
using System;
using Microsoft.AspNetCore.Authentication.Cookies;
using CoreMVCAgenda.Infrastructure.Abstract;
using CoreMVCAgenda.Infrastructure.Concrete;
using CoreMVCAgenda.Infrastructure;
using Swashbuckle.AspNetCore.SwaggerGen;
using Microsoft.AspNetCore.Diagnostics;
using Newtonsoft.Json;

namespace CoreMVCApp
{
    public class Startup
    {
        public Startup(IHostingEnvironment env)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(env.ContentRootPath)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true)
                .AddEnvironmentVariables();

            if (env.IsDevelopment())
            {
                // This will push telemetry data through Application Insights pipeline faster, allowing you to view results immediately.
                builder.AddApplicationInsightsSettings(developerMode: true);
            }
            Configuration = builder.Build();
        }

        public IConfigurationRoot Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            // Add framework services.
            services.AddApplicationInsightsTelemetry(Configuration);            

            services.AddDbContext<AgendaContext>(options => options.UseMySQL(Configuration.GetConnectionString("DefaultConnection")));

            services.AddAuthentication(options =>
            {
                options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        
            });

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IEventRepository,EventRepository>();
            services.AddScoped<ILocationRepository,LocationRepository>();
            services.AddScoped<ICommentRepository,CommentRepository>();
            services.AddScoped<IAuthProvider, CustomAuthProvider>();
            services.AddScoped<ITokenProvider, TokenProvider>();

            services.AddCors(options => {
                options.AddPolicy("CorsPolicy",
            builder => builder.AllowAnyOrigin()
                              .AllowAnyMethod()
                              .AllowAnyHeader()
                              .AllowCredentials());
            });

            // Configure using a sub-section of the appsettings.json file.
            services.Configure<TokenDomainOptions>(Configuration.GetSection("TokenDomain"));


            services.AddMvc()
                .AddJsonOptions(options =>
                {
                    options.SerializerSettings.PreserveReferencesHandling = Newtonsoft.Json.PreserveReferencesHandling.Objects;
                });
            
            // Register the Swagger generator, defining one or more Swagger documents
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Swashbuckle.AspNetCore.Swagger.Info { Title = "Agenda Services", Version = "v1" });
                c.OperationFilter<AddRequiredHeaderParameter>();
                // Set the comments path for the Swagger JSON and UI.
                var basePath = Microsoft.Extensions.PlatformAbstractions.PlatformServices.Default.Application.ApplicationBasePath;
                var xmlPath = System.IO.Path.Combine(basePath, "CoreMVCAgenda.xml");
                c.IncludeXmlComments(xmlPath);
            });

            services.AddMemoryCache(); // Adds a default in-memory implementation of IDistributedCache
            services.AddSession(options =>
            {
                // Set a short timeout for easy testing.
                //options.IdleTimeout = TimeSpan.FromSeconds(10);
                options.CookieHttpOnly = true;
            });

            services.AddAuthorization();

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env, ILoggerFactory loggerFactory)
        {
            loggerFactory.AddConsole(Configuration.GetSection("Logging"));
            loggerFactory.AddDebug();

            //always the first
            PathString pathbase = new PathString("/agenda");
            app.UsePathBase(pathbase);

            app.UseApplicationInsightsRequestTelemetry();
           
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseBrowserLink();
            }
            else
            {
                //execute from bottom to top
                app.UseExceptionHandler("/Home/Error");
                app.UseExceptionHandler(handler =>
                {
                    handler.Run(async context =>
                    {
                        var exception = context.Features.Get<IExceptionHandlerFeature>().Error;

                        if (context.Request.Path.StartsWithSegments("/APIEvents") || context.Request.Path.StartsWithSegments("/APILocations"))
                        {
                            context.Response.ContentType = "application/json";
                            var response = new
                            {
                                Error = exception.Message
                            };
                            await context.Response.WriteAsync(JsonConvert.SerializeObject(response));
                        }
                        else
                        {
                            // lose the stack trace, otherwise you could rewrap it in another exception
                            throw exception;
                        }
                    });
                });
            }

            app.UseApplicationInsightsExceptionTelemetry();

            app.UseStaticFiles();

            //to access files outside the root
            //app.UseFileServer(new FileServerOptions()
            //{
            //    FileProvider = new PhysicalFileProvider(Directory.GetCurrentDirectory()),
            //    RequestPath = new PathString("/agenda"),
            //    EnableDirectoryBrowsing = true
            //});

            app.UseCookieAuthentication(new CookieAuthenticationOptions
            {
               LoginPath = new PathString("/Account/Login"),
                AutomaticAuthenticate = true,
                AutomaticChallenge = true
            });

            app.UseJwtBearerAuthentication(new JwtBearerOptions()
            {
                Audience = Configuration.GetSection("TokenDomain:Consumer").Value, //this server
                Authority = Configuration.GetSection("TokenDomain:Issuer").Value, //authentication server
                AutomaticAuthenticate = false,
                RequireHttpsMetadata = false
            });

            // IMPORTANT: This session call MUST go before UseMvc()
            app.UseSession();

            app.UseCors("CorsPolicy");

            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.), specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/agenda/swagger/v1/swagger.json", "Agenda Services - V1");
            });

            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "default",
                    template: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
