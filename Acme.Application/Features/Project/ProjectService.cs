using Acme.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Acme.Domain.Entities;
//namespace Acme.Application.Features.Project;
namespace Acme.Application.Features.Project
{
    public class ProjectService
    {
        private readonly IProjectRepository _repo;

        public ProjectService(IProjectRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Acme.Domain.Entities.Project>> GetAllProjects()
        {
            return await _repo.GetAllAsync();
        }
    }
}
