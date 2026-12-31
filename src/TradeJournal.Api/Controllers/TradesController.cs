using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TradeJounal.Application.Interface;

namespace TradeJournal.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class TradesController(ITradeReadRepository readRepository) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] Guid? userId = null,
            [FromQuery] string? status = null,
            [FromQuery] string? ticker = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken ct = default)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var result = await readRepository.GetPagedAsync(userId, status, ticker, page, pageSize, ct);
            return Ok(result);
        }
    }
}
