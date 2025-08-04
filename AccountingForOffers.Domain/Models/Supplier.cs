namespace AccountingForOffers.Domain.Models
{
    public sealed class Supplier : Entity
    {
        public string Name { get; set; }
        public DateTime CreationDate { get; set; }
    }
}
