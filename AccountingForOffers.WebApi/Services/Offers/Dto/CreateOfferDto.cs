namespace AccountingForOffers.WebApi.Services.Offers.Dto
{
    public class CreateOfferDto
    {
        public string? Mark { get; set; }
        public string? Model { get; set; }
        public int SupplierId { get; set; }
    }
}
