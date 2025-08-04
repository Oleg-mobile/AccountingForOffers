using AccountingForOffers.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace AccountingForOffers.Domain
{
    public class AccountingForOffersContext : DbContext
    {
        public DbSet<Offer> Offers { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }

        public AccountingForOffersContext(DbContextOptions options) : base(options)
        {
        }
    }
}
