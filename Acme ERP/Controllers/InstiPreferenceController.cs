using Acme.Application.Features.InstiPreference;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Acme.Domain.Entities;
namespace Acme_ERP.Controllers
{
    [ApiController]
    [Route("api/insti-preference")]
    public class InstiPreferenceController : ControllerBase
    {
        private readonly InstiPreferenceService _service;

        public InstiPreferenceController(InstiPreferenceService service)
        {
            _service = service;
        }

        [HttpGet]
        //[Authorize]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAll();
            return Ok(data);
        }
    }
}
