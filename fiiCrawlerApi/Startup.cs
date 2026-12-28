using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using fiiCrawlerCore.Interfaces;
using fiiCrawlerInfrastructure.Autenticacao.Seguranca;
using fiiCrawlerInfrastructure.Cache;
using fiiCrawlerInfrastructure.DbContexts;
using fiiCrawlerInfrastructure.Repositories;
using fiiCrawlerInfrastructure.WebScraper;

namespace fiiCrawlerApi
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }    
        private fiiCrawlerInfrastructure.QuartzScheduler.Scheduler scheduler = new fiiCrawlerInfrastructure.QuartzScheduler.Scheduler();

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {            
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", 
                    new OpenApiInfo { 
                        Title = "fiiCrawlerApi", 
                        Version = "v1",
                        Contact = new OpenApiContact { 
                                Name = "Aaron Carvalho", 
                                Url = new System.Uri("https://github.com/AaronCrvl"), 
                                Email = "carvalhosins@gmail.com" 
                        } 
                    });
            });

            services.AddCors();
            services.AddControllers();

            // Implementações da Infrastructure para os contratos do Core
            services.AddTransient<IGerenciadorDeCache, GerenciadorDeCache>();
            services.AddTransient<ICrawler, Crawler>();
            services.AddTransient<UsuarioContext>();
            services.AddTransient<IUsuarioRepositorie, UsuarioRepositorie>();

            // A api não inicia sem a chave de assinatura configurada
            var chave = Token.LerChave(Configuration);
            services.AddSingleton<Token>();

            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = chave,
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {            
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "fiiCrawlerApi v1"));
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseCors(x => x
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader());

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });                                  

            // Chamada sem await para 
            // a função de comporte de forma assíncrona
            // this.scheduler.startSchedulerAsync();
        }
           
    }
}
