using Acme.Application.DTOs;
using Acme.Application.Features.ProjectCategoryFeature;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Acme_ERP.Controllers
{
    [ApiController]
    [Route("api/project-category")]
    public class ProjectCategoryController : ControllerBase
    {
        private readonly ProjectCategoryService _service;

        public ProjectCategoryController(ProjectCategoryService service)
        {
            _service = service;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAll();
            return Ok(data);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _service.GetById(id);
            if (data == null) return NotFound();

            return Ok(data);
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(CreateProjectCategoryDto dto)
        {
            await _service.Create(dto);
            return Ok("Created successfully");
        }

        // UPDATE
        [HttpPut]
        public async Task<IActionResult> Update(UpdateProjectCategoryDto dto)
        {
            var result = await _service.Update(dto);
            if (!result) return NotFound();

            return Ok("Updated successfully");
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.Delete(id);
            if (!result) return NotFound();

            return Ok("Deleted successfully");
        }
    }
}
