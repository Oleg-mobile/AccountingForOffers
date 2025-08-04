using AccountingForOffers.Domain;
using AccountingForOffers.Domain.Models;
using AccountingForOffers.WebApi.Services.Offers.Dto;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AccountingForOffers.WebApi.Services.Offers
{
    public class OfferService : AccountingForOffersService, IOfferService
    {
        public OfferService(AccountingForOffersContext context, IMapper mapper) : base(context, mapper)
        {
        }
        public async Task Create(CreateOfferDto offerDto)
        {
            var isOfferExist = Context.Offers.Any(o =>
                o.Mark == offerDto.Mark &&
                o.Model == offerDto.Model &&
                o.SupplierId == offerDto.SupplierId);

            if (isOfferExist)
            {
                throw new Exception($"The {offerDto.Mark} - {offerDto.Model} offer already exists");
            }

            var isSupplierExist = Context.Suppliers.Any(s => s.Id == offerDto.SupplierId);

            if (!isSupplierExist)
            {
                throw new Exception($"Supplier with id = {offerDto.SupplierId} not found");
            }

            var offer = Mapper.Map<Offer>(offerDto);
            offer.RegistrationDate = DateTime.Now;

            await Context.Offers.AddAsync(offer);
            await Context.SaveChangesAsync();
        }

        public async Task<OffersInfo> GetOffers(string? key)
        {
            IQueryable<Offer> query = Context.Offers;

            if (!string.IsNullOrEmpty(key))
            {
                query = query.Include(o => o.Supplier)
                            .Where(o =>
                                o.Mark.Trim().ToLower().Contains(key.Trim().ToLower()) ||
                                o.Model.Trim().ToLower().Contains(key.Trim().ToLower()) ||
                                o.Supplier.Name.Trim().ToLower().Contains(key.Trim().ToLower()));
            }

            var offers = await query.Select(o => new OfferDto()
            {
                Id = o.Id,
                Mark = o.Mark,
                Model = o.Model,
                Supplier = o.Supplier.Name,
                RegistrationDate = o.RegistrationDate
            }).ToListAsync();

            if (offers is null || offers.Count == 0)
            {
                return new OffersInfo(offers, 0);
            }

            return new OffersInfo(offers, Context.Offers.Count());
        }

        public async Task<List<PopularSupplier>> GetPopularSuppliers()
        {
            var popularSupplier = Context.Offers.Include(o => o.Supplier)
                                                    .GroupBy(o => o.Supplier.Name)
                                                    .Select(g => new PopularSupplier
                                                    {
                                                        Name = g.Key,
                                                        OffersCount = g.Count()
                                                    })
                                                    .OrderByDescending(p => p.OffersCount)
                                                    .Take(3)
                                                    .ToList();
            return popularSupplier;
        }
    }
}
