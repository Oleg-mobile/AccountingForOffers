using AccountingForOffers.WebApi.Services.Offers.Dto;

namespace AccountingForOffers.WebApi.Services.Offers
{
    public interface IOfferService
    {
        Task<OffersInfo> GetOffers(string? key);
        Task Create(CreateOfferDto offer);
        Task<List<PopularSupplier>> GetPopularSuppliers();
    }
}
