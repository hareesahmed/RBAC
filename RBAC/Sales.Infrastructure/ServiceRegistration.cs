
using Microsoft.Extensions.DependencyInjection;
using Sales.Domain.IRepository.BusinessTypes;
using Sales.Domain.IRepository.EnquiryTypes;
using Sales.Domain.IRepository.PriceRange;
using Sales.Domain.IRepository.SalesType;
using Sales.Infrastructure.Repository.BusinessTypes;
using Sales.Infrastructure.Repository.EnquiryTypes;
using Sales.Infrastructure.Repository.PriceRange;
using Sales.Infrastructure.Repository.SalesType;
using UserManagement.Infrastructure.DbConnection;

namespace Sales.Infrastructure
{
    public static class ServiceRegistration
    {
        public static void AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddScoped<IEnquiryTypeRepository,EnquiryTypeRepository>();
            services.AddScoped<IBusinessTypeRepository,BusinessTypeRepository>();
            services.AddScoped<IPriceRangeRepository,PriceRangeRepository>();
            services.AddScoped<ISalesTypeRepository,SalesTypeRepository>();

            services.AddSingleton<DapperContext>();
        }
    }
}
