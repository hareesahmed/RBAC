
using Microsoft.Extensions.DependencyInjection;
using Core.Domain.IRepository.BusinessTypes;
using Core.Infrastructure.Repository.BusinessTypes;
using Core.Infrastructure.DbConnection;
using Core.Domain.IRepository.Contact;
using Core.Infrastructure.Repository.Contact;
using Core.Domain.IRepository.Cities;
using Core.Infrastructure.Repository.Cities;
using Core.Domain.IRepository.Countries;
using Core.Infrastructure.Repository.Countries;
using Core.Domain.IRepository.ArtworkMaster;
using Core.Infrastructure.Repository.ArtworkMaster;
using Core.Domain.IRepository.ArtworkDetail;
using Core.Infrastructure.Repository.ArtworkDetail;
using IRepository.Currencies;
using Core.Infrastructure.Repository.Currencies;
using Core.Infrastructure.IRepository.Years;
using Core.Infrastructure.Repository.Years;

namespace Sales.Infrastructure
{
    public static class ServiceRegistration
    {
        public static void AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddScoped<IBusinessTypeRepository,BusinessTypeRepository>();
            services.AddScoped<IContactRepository,ContactRepository>();
            services.AddScoped<ICityRepository,CityRepository>();
            services.AddScoped<ICountryRepository,CountryRepository>();
            services.AddScoped<IArtworkMasterRepository,ArtworkMasterRepository>();
            services.AddScoped<IArtworkDetailRepository,ArtworkDetailRepository>();
            services.AddScoped<ICurrencyRepository,CurrencyRepository>();
            services.AddScoped<IYearRepository,YearRepository>();

            services.AddSingleton<DapperContext>();
        }
    }
}
