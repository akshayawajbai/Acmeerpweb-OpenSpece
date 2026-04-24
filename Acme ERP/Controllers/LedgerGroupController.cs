using Acme.Application.Features.LedgerGroupFeature;
using Acme.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Acme_ERP.Controllers
{
    [ApiController]
    [Route("api/ledger-group")]
    public class LedgerGroupController : ControllerBase
    {
        private readonly LedgerGroupService _service;

        public LedgerGroupController(LedgerGroupService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LedgerGroupCreateRequestDto request)
        {
            try
            {
                var groupId = await _service.Add(request);
                return CreatedAtAction(nameof(GetById), new { id = groupId }, new { groupId });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] LedgerGroupUpdateRequestDto request)
        {
            try
            {
                var updated = await _service.Update(id, request);
                if (!updated)
                {
                    return NotFound(new { message = "Ledger group not found." });
                }

                return Ok(new { message = "Ledger group updated successfully." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.Delete(id);
            if (!deleted)
            {
                return NotFound(new { message = "Ledger group not found." });
            }

            return Ok(new { message = "Ledger group deleted successfully." });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _service.GetById(id);
            if (item == null)
            {
                return NotFound(new { message = "Ledger group not found." });
            }

            return Ok(item);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int displayInputLan = 0)
        {
            var data = await _service.GetAll(displayInputLan);
            return Ok(data);
        }

        [HttpGet("nature/{natureId}")]
        public async Task<IActionResult> GetByNature(int natureId)
        {
            var data = await _service.GetByNature(natureId);
            return Ok(data);
        }
    }
}
