using System.ComponentModel.DataAnnotations.Schema;

namespace AccountingForOffers.Domain.Models
{
    public sealed class Offer : Entity
    {
        public string Mark { get; set; }
        public string Model { get; set; }
        public int SupplierId { get; set; }

        [ForeignKey("SupplierId")]
        public Supplier Supplier { get; set; }
        public DateTime RegistrationDate { get; set; }
    }
}
