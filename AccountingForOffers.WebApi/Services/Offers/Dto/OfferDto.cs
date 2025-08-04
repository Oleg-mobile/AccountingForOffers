namespace AccountingForOffers.WebApi.Services.Offers.Dto
{
    public class OfferDto
    {
        public int Id { get; set; }
        public string? Mark { get; set; }
        public string? Model { get; set; }
        public string? Supplier { get; set; }
        public DateTime RegistrationDate { get; set; }
    }
}
