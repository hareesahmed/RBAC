using Core.Domain.IRepository.ArtworkDetail;
using Core.Domain.IRepository.ArtworkMaster;
using Core.Domain.IRepository.Cities;
using Core.Domain.IRepository.Contact;
using Core.Domain.IRepository.Countries;
using Core.Domain.IRepository.Customer;
using Core.Domain.IRepository.Discount;
using Core.Domain.IRepository.PriceType;
using Core.Domain.IRepository.ShipmentMode;
using Core.Domain.IRepository.Vendor;
using Core.Infrastructure.DbConnection;
using Core.Infrastructure.IRepository.Years;
using Core.Infrastructure.Repository.ArtworkDetail;
using Core.Infrastructure.Repository.ArtworkMaster;
using Core.Infrastructure.Repository.Cities;
using Core.Infrastructure.Repository.Contact;
using Core.Infrastructure.Repository.Countries;
using Core.Infrastructure.Repository.Currencies;
using Core.Infrastructure.Repository.Customer;
using Core.Infrastructure.Repository.Discount;
using Core.Infrastructure.Repository.PriceType;
using Core.Infrastructure.Repository.ShipmentMode;
using Core.Infrastructure.Repository.Vendor;
using Core.Infrastructure.Repository.Years;
using IRepository.Currencies;
using Microsoft.Extensions.DependencyInjection;

namespace Sales.Infrastructure
{
    public static class ServiceRegistration
    {
        public static void AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddScoped<IContactRepository,ContactRepository>();
            services.AddScoped<ICityRepository,CityRepository>();
            services.AddScoped<ICountryRepository,CountryRepository>();
            services.AddScoped<IArtworkMasterRepository,ArtworkMasterRepository>();
            services.AddScoped<IArtworkDetailRepository,ArtworkDetailRepository>();
            services.AddScoped<ICurrencyRepository,CurrencyRepository>();
            services.AddScoped<IYearRepository,YearRepository>();

            services.AddScoped<ICustomerRepository,CustomerRepository>();
            services.AddScoped<IShipmentModeRepository,ShipmentModeRepository>();
            services.AddScoped<IPriceTypeRepository,PriceTypeRepository>();
            services.AddScoped<IDiscountRepository,DiscountRepository>();
            services.AddScoped<IVendorRepository,VendorRepository>();
            services.AddSingleton<DapperContext>();
        }
    }
}
