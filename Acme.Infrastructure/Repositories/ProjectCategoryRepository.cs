using Acme.Application.DTOs;
using Acme.Application.Interfaces;
using Acme.Domain.Entities;
using Acme.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Infrastructure.Repositories
{
    public class ProjectCategoryRepository : IProjectCategoryRepository
    {
        private readonly AppDbContext _context;

        public ProjectCategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProjectCategory>> GetAllAsync()
        {
            return await _context.ProjectCategories.ToListAsync();
        }

        public async Task<ProjectCategory?> GetByIdAsync(int id)
        {
            return await _context.ProjectCategories
                .FirstOrDefaultAsync(x => x.ProjectCategoryId == id);
        }

        public async Task AddAsync(ProjectCategory entity)
        {
            await _context.ProjectCategories.AddAsync(entity);
        }

        public Task UpdateAsync(ProjectCategory entity)
        {
            _context.ProjectCategories.Update(entity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(ProjectCategory entity)
        {
            _context.ProjectCategories.Remove(entity);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task<List<ProjectCategoryDto>> GetAllWithItrGroupAsync()
        {
            var data = await (
                from pc in _context.ProjectCategories
                join itr in _context.ProjectCatogoryITRgroup
                    on pc.ProjectCategoryItrGroupId equals itr.ProjectITRgroupID into itrJoin
                from itr in itrJoin.DefaultIfEmpty() // LEFT JOIN
                select new ProjectCategoryDto
                {
                    projectCategoryId = pc.ProjectCategoryId,
                    projectCategoryName = pc.ProjectCategoryName,
                    ITRGroup = itr != null ? itr.ProjectITRgroup : null
                }
            ).ToListAsync();

            return data;
        }
        public async Task<ProjectCategoryDto?> GetById(int id)
        {
            var data = await (
                from pc in _context.ProjectCategories
                join itr in _context.ProjectCatogoryITRgroup
                    on pc.ProjectCategoryItrGroupId equals itr.ProjectITRgroupID into itrJoin
                from itr in itrJoin.DefaultIfEmpty()
                where pc.ProjectCategoryId == id
                select new ProjectCategoryDto
                {
                    projectCategoryId = pc.ProjectCategoryId,
                    projectCategoryName = pc.ProjectCategoryName,
                    ITRGroup = itr != null ? itr.ProjectITRgroup : null
                }
            ).FirstOrDefaultAsync();

            return data;
        }
    }
}
