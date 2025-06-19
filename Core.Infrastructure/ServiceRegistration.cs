
using Microsoft.Extensions.DependencyInjection;
using Core.Domain.IRepository.BusinessTypes;
using Core.Infrastructure.Repository.BusinessTypes;
using Core.Infrastructure.DbConnection;

namespace Sales.Infrastructure
{
    public static class ServiceRegistration
    {
        public static void AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddScoped<IBusinessTypeRepository,BusinessTypeRepository>();

            services.AddSingleton<DapperContext>();
        }
    }
}
