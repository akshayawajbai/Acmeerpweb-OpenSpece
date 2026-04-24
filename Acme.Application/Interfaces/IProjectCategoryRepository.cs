using Acme.Application.DTOs;
using Acme.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Application.Interfaces
{
    public interface IProjectCategoryRepository
    {
        Task<List<ProjectCategory>> GetAllAsync();
        Task<List<ProjectCategoryDto>> GetAllWithItrGroupAsync();
        Task<ProjectCategory?> GetByIdAsync(int id);
        Task AddAsync(ProjectCategory entity);
        Task UpdateAsync(ProjectCategory entity);
        Task DeleteAsync(ProjectCategory entity);
        Task SaveChangesAsync();
    }
}
