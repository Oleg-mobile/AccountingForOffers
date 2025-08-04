namespace AccountingForOffers.WebApi.Services.Offers.Dto
{
    public class OffersInfo
    {
        public List<OfferDto> Offers { get; set; }
        public int OffersCount { get; set; }

        public OffersInfo(List<OfferDto> offers, int offersCount)
        {
            Offers = offers;
            OffersCount = offersCount;
        }
    }
}
