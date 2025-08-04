using AccountingForOffers.WebApi.Services.Offers;

namespace AccountingForOffers.WebApi.Extensions
{
    public static class ServicesCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddTransient<IOfferService, OfferService>();

            return services;
        }
    }
}
