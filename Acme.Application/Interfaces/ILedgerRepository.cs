using Acme.Application.DTOs;
using Acme.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Application.Interfaces
{
    public interface ILedgerRepository
    {
        Task<List<LedgerDto>> GetFilteredLedgersAsync(string? type);
        Task<List<LedgerDto>> GetLedgersByProjectIdAsync(int projectId);
    }
}
