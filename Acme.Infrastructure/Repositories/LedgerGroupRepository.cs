using Acme.Application.DTOs;
using Acme.Application.Interfaces;
using Acme.Domain.Entities;
using Acme.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Infrastructure.Repositories
{
    public class LedgerGroupRepository : ILedgerGroupRepository
    {
        private readonly AppDbContext _context;

        public LedgerGroupRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> AddAsync(LedgerGroupCreateRequestDto request)
        {
            var entity = new LedgerGroup
            {
                GroupCode = request.GroupCode,
                LedgerGroups = request.LedgerGroup,
                DisplayLedgerGroup = request.DisplayLedgerGroup,
                ParentGroupId = request.ParentGroupId,
                NatureId = request.NatureId,
                MainGroupId = request.MainGroupId,
                ImageId = request.ImageId,
                AccessFlag = 0,
                SortOrder = request.SortOrder
            };

            _context.LedgerGroup.Add(entity);
            await _context.SaveChangesAsync();

            return entity.GroupId ?? 0;
        }

        public async Task<bool> UpdateAsync(int groupId, LedgerGroupUpdateRequestDto request)
        {
            var entity = await _context.LedgerGroup
                .FirstOrDefaultAsync(x => x.GroupId == groupId);

            if (entity == null)
                return false;

            entity.GroupCode = request.GroupCode;
            entity.LedgerGroups = request.LedgerGroup;
            entity.DisplayLedgerGroup = request.DisplayLedgerGroup;
            entity.ParentGroupId = request.ParentGroupId;
            entity.NatureId = request.NatureId;
            entity.MainGroupId = request.MainGroupId;
            entity.ImageId = request.ImageId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int groupId)
        {
            var entity = await _context.LedgerGroup
                .FirstOrDefaultAsync(x => x.GroupId == groupId);

            if (entity == null)
                return false;

            _context.LedgerGroup.Remove(entity);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<LedgerGroupResponseDto?> GetByIdAsync(int groupId)
        {
            return await _context.LedgerGroup
                .Where(x => x.GroupId == groupId)
                .Select(x => new LedgerGroupResponseDto
                {
                    GroupId = x.GroupId,
                    GroupCode = x.GroupCode,
                    LedgerGroup = x.LedgerGroups,
                    DisplayLedgerGroup = x.DisplayLedgerGroup,
                    ParentGroupId = x.ParentGroupId,
                    NatureId = x.NatureId,
                    MainGroupId = x.MainGroupId,
                    ImageId = x.ImageId,
                    SortOrder = x.SortOrder
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<LedgerGroupListItemDto>> GetAllAsync(int displayInputLan)
        {
            return await _context.LedgerGroup
                .Select(x => new LedgerGroupListItemDto
                {
                    GroupId = x.GroupId,
                    LedgerGroup = displayInputLan == 1
                        ? (x.DisplayLedgerGroup ?? x.LedgerGroups)
                        : x.LedgerGroups,
                    ParentGroupId = x.ParentGroupId,
                    ImageId = x.ImageId
                })
                .ToListAsync();
        }

        public async Task<List<LedgerGroupWithLedgerDto>> GetByNatureAsync(int natureId)
        {
            var groups = await _context.LedgerGroup
                .Where(g => g.NatureId == natureId && g.GroupId.HasValue)
                .Select(g => new LedgerGroupWithLedgerDto
                {
                    groupId = g.GroupId,
                    groupName = g.LedgerGroups,
                    ledgers = new List<LedgerDto>()
                })
                .ToListAsync();

            if (groups.Count == 0)
            {
                return groups;
            }

            var groupIds = groups
                .Select(g => g.groupId)
                .OfType<int>()
                .ToList();

            var ledgers = await _context.Ledgers
                .Where(l => l.GroupId.HasValue && groupIds.Contains(l.GroupId.Value))
                .Select(l => new
                {
                    l.GroupId,
                    Ledger = new LedgerDto
                    {
                        LedgerId = l.LedgerId,
                        LedgerName = l.LedgerName,
                        GroupId = l.GroupId
                    }
                })
                .ToListAsync();

            var ledgersByGroupId = ledgers
                .Where(x => x.GroupId.HasValue)
                .GroupBy(x => x.GroupId!.Value)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(item => item.Ledger).ToList());

            foreach (var group in groups)
            {
                if (group.groupId.HasValue && ledgersByGroupId.TryGetValue(group.groupId.Value, out var groupLedgers))
                {
                    group.ledgers = groupLedgers;
                    continue;
                }

                group.ledgers = new List<LedgerDto>();
            }

            return groups;
        }

        private static void AddParameter(IDbCommand command, string name, object? value)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }

        private static async Task OpenConnectionAsync(System.Data.Common.DbConnection connection)
        {
            if (connection.State != ConnectionState.Open)
            {
                await connection.OpenAsync();
            }
        }
    }
}
