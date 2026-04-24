using Acme.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Application.Interfaces
{
    public interface ILedgerGroupRepository
    {
        Task<int> AddAsync(LedgerGroupCreateRequestDto request);
        Task<bool> UpdateAsync(int groupId, LedgerGroupUpdateRequestDto request);
        Task<bool> DeleteAsync(int groupId);
        Task<LedgerGroupResponseDto?> GetByIdAsync(int groupId);
        Task<List<LedgerGroupListItemDto>> GetAllAsync(int displayInputLan);
        Task<List<LedgerGroupWithLedgerDto>> GetByNatureAsync(int natureId);
    }
}
