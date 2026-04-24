using Acme.Application.Features.Ledgers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Acme_ERP.Controllers
{
    [ApiController]
    [Route("api/ledger")]
    //[Authorize] 
    public class LedgerController : ControllerBase
    {
        private readonly LedgerService _service;

        public LedgerController(LedgerService service)
        {
            _service = service;
        }
        [HttpGet("filter")]
        public async Task<IActionResult> GetFiltered([FromQuery] string? type)
        {
            var data = await _service.GetFilteredLedgers(type);
            return Ok(data);
        }

        [HttpGet("by-project/{projectId}")]
        public async Task<IActionResult> GetByProject(int projectId)
        {
            var data = await _service.GetLedgersByProject(projectId);
            return Ok(data);
        }
    }
}
