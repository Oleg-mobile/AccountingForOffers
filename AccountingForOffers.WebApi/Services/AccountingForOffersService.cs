using AccountingForOffers.Domain;
using AutoMapper;

namespace AccountingForOffers.WebApi.Services
{
    public class AccountingForOffersService
    {
        protected AccountingForOffersContext Context { get; private set; }
        protected IMapper Mapper { get; set; }

        public AccountingForOffersService(AccountingForOffersContext context, IMapper mapper)
        {
            Context = context;
            Mapper = mapper;
        }
    }
}
