using Acme.Application.DTOs;
using Acme.Application.Interfaces;
using Acme.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Application.Features.Ledgers
{
    public class LedgerService
    {
        private readonly ILedgerRepository _repo;

        public LedgerService(ILedgerRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<LedgerDto>> GetFilteredLedgers(string? type)
        {
            return await _repo.GetFilteredLedgersAsync(type);
        }

        public async Task<List<LedgerDto>> GetLedgersByProject(int projectId)
        {
            return await _repo.GetLedgersByProjectIdAsync(projectId);
        }
    }
}
