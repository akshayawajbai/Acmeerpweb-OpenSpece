using Acme.Application.DTOs;
using Acme.Application.Interfaces;
using Acme.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Application.Features.ProjectCategoryFeature
{
    public class ProjectCategoryService
    {
        private readonly IProjectCategoryRepository _repo;

        public ProjectCategoryService(IProjectCategoryRepository repo)
        {
            _repo = repo;
        }

        // GET ALL
        public async Task<List<ProjectCategoryDto>> GetAll()
        {
            return await _repo.GetAllWithItrGroupAsync();
        }

        // GET BY ID
        public async Task<ProjectCategoryDto?> GetById(int id)
        {
            var x = await _repo.GetByIdAsync(id);
            if (x == null) return null;

            return new ProjectCategoryDto
            {
                projectCategoryId = x.ProjectCategoryId,
                projectCategoryName = x.ProjectCategoryName,

            };
        }

        // CREATE
        public async Task Create(CreateProjectCategoryDto dto)
        {
            var entity = new ProjectCategory
            {
                ProjectCategoryName = dto.ProjectCategoryName,
                ProjectCategoryGroupId = dto.ProjectCategoryGroupId,
                ProjectCategoryItrGroupId = 1
            };

            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();
        }

        // UPDATE
        public async Task<bool> Update(UpdateProjectCategoryDto dto)
        {
            var entity = await _repo.GetByIdAsync(dto.ProjectCategoryId);
            if (entity == null) return false;

            entity.ProjectCategoryName = dto.ProjectCategoryName;
            entity.ProjectCategoryGroupId = dto.ProjectCategoryGroupId;
            entity.ProjectCategoryItrGroupId = 1;

            await _repo.UpdateAsync(entity);
            await _repo.SaveChangesAsync();

            return true;
        }

        // DELETE
        public async Task<bool> Delete(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;

            await _repo.DeleteAsync(entity);
            await _repo.SaveChangesAsync();

            return true;
        }
    }
}
