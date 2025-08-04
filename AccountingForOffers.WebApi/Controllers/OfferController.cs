using AccountingForOffers.WebApi.Services.Offers;
using AccountingForOffers.WebApi.Services.Offers.Dto;
using Microsoft.AspNetCore.Mvc;

namespace AccountingForOffers.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OfferController : ControllerBase
    {
        private readonly IOfferService _offerService;

        public OfferController(IOfferService offerService)
        {
            _offerService = offerService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> CreateOffer(CreateOfferDto offerDto)
        {
            try
            {
                await _offerService.Create(offerDto);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetOffers(string? key = null)
        {
            var offers = await _offerService.GetOffers(key);

            return Ok(offers);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetPopularSuppliers()
        {
            var suppliers = await _offerService.GetPopularSuppliers();

            return Ok(suppliers);
        }
    }
}
