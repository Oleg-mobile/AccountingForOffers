using AccountingForOffers.Domain.Models;
using AccountingForOffers.WebApi.Services.Offers.Dto;
using AutoMapper;

namespace AccountingForOffers.WebApi.Mapping
{
    public class DtoToEntityProfile : Profile
    {
        public DtoToEntityProfile()
        {
            CreateMap<CreateOfferDto, Offer>();
        }
    }
}
