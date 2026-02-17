using Infrastructure.Repositories;
using Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Infrastructure.Data;
using Infrastructure.Identity;
using Application.Services.Identitys;
using Application.Services.Identity;

namespace Infrastructure.DependencyInjection
{
    public static class ServiceContainer
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
        //    Add infrastructure services here,e.g., DbContext, repositories, etc.
         services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("CRMDemoSQLConnection")), ServiceLifetime.Scoped
                );

                services.AddScoped<ICustomer, CustomerRepository>();
                services.AddScoped<ICampaign, CampaignRepository>();
                services.AddScoped<ISupportTicket, SupportTicketRepository>();
                services.AddScoped<IIdentity, IdentityRepository>();

                
            return services;

        }
    }
}