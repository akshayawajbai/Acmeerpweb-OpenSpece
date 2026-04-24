using Acme.Application.DTOs;
using Acme.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Application.Features.LedgerGroupFeature
{
    public class LedgerGroupService
    {
        private readonly ILedgerGroupRepository _repo;

        public LedgerGroupService(ILedgerGroupRepository repo)
        {
            _repo = repo;
        }

        public async Task<int> Add(LedgerGroupCreateRequestDto request)
        {
            ValidateRequest(request);
            return await _repo.AddAsync(request);
        }

        public async Task<bool> Update(int groupId, LedgerGroupUpdateRequestDto request)
        {
            if (request.GroupId.HasValue && request.GroupId.Value != groupId)
            {
                throw new ArgumentException("Route id and payload groupId do not match.");
            }

            ValidateRequest(request);
            return await _repo.UpdateAsync(groupId, request);
        }

        public async Task<bool> Delete(int groupId)
        {
            return await _repo.DeleteAsync(groupId);
        }

        public async Task<LedgerGroupResponseDto?> GetById(int groupId)
        {
            return await _repo.GetByIdAsync(groupId);
        }

        public async Task<List<LedgerGroupListItemDto>> GetAll(int displayInputLan)
        {
            return await _repo.GetAllAsync(displayInputLan);
        }

        public async Task<List<LedgerGroupWithLedgerDto>> GetByNature(int natureId)
        {
            return await _repo.GetByNatureAsync(natureId);
        }

        private static void ValidateRequest(LedgerGroupCreateRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.GroupCode))
            {
                throw new ArgumentException("GroupCode is required.");
            }

            if (string.IsNullOrWhiteSpace(request.LedgerGroup))
            {
                throw new ArgumentException("LedgerGroup is required.");
            }
        }
    }
}
