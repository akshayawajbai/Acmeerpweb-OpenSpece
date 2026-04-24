using Acme.Application.DTOs;
using Acme.Application.Interfaces;
using Acme.Domain.Entities;
using Acme.Domain.Enums;
using Acme.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Infrastructure.Repositories
{
    public class LedgerRepository : ILedgerRepository
    {
        private readonly AppDbContext _context;
        public LedgerRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<LedgerDto>> GetFilteredLedgersAsync(string? type)
        {
            var query =
                from l in _context.Ledgers
                join g in _context.LedgerGroup
                    on l.GroupId equals g.GroupId into lg
                from g in lg.DefaultIfEmpty()
                select new { l, g };

            // 🔥 APPLY FILTERS
            if (type == "FD")
            {
                query = query.Where(x =>
                    x.l.GroupId == (int)FixedLedgerGroup.FixedDeposit);
            }
            else if (type == "TDS")
            {
                query = query.Where(x =>
                    x.l.IsTdsLedger == 1); // adjust type if bool
            }
            else if (type == "SUNDRY")
            {
                query = query.Where(x =>
                    x.l.GroupId == (int)TDSDefaultLedgers.SunderyCreditors ||
                    x.l.GroupId == (int)TDSDefaultLedgers.SundryDebtors);
            }
            else if (type == "CASH")
            {
                query = query.Where(x =>
                    x.l.GroupId == (int)FixedLedgerGroup.Cash);
            }
            else if (type == "Bank")
            {
                query = query.Where(x =>
                    x.l.GroupId == (int)FixedLedgerGroup.BankAccounts);
            }
            else
            {
                // 🔴 DEFAULT (HIDE SOME)
                query = query.Where(x =>
                    x.l.GroupId != (int)FixedLedgerGroup.Cash &&
                    x.l.GroupId != (int)FixedLedgerGroup.FixedDeposit &&
                    x.l.GroupId != (int)FixedLedgerGroup.BankAccounts &&
                    x.l.GroupId != (int)TDSDefaultLedgers.SunderyCreditors &&
                    x.l.GroupId != (int)TDSDefaultLedgers.SundryDebtors
                );
            }

            var data = await query
                .Select(x => new LedgerDto
                {
                    LedgerId = x.l.LedgerId,
                    LedgerCode = x.l.LedgerCode,
                    LedgerName = x.l.LedgerName,
                    GroupId = x.l.GroupId,
                    GroupName = x.g != null ? x.g.LedgerGroups : null
                })
                .ToListAsync();

            return data;
        }
        public async Task<List<LedgerDto>> GetLedgersByProjectIdAsync(int projectId)
        {
            var data = await (
                from pl in _context.ProjectLedgers
                join l in _context.Ledgers
                    on pl.LedgerId equals l.LedgerId
                join g in _context.LedgerGroup
                    on l.GroupId equals g.GroupId into lg
                from g in lg.DefaultIfEmpty()
                where pl.ProjectId == projectId
                select new LedgerDto
                {
                    LedgerId = l.LedgerId,
                    LedgerCode = l.LedgerCode,
                    LedgerName = l.LedgerName,
                    GroupId = l.GroupId,
                    GroupName = g != null ? g.LedgerGroups : null
                }
            ).ToListAsync();

            return data;
        }
    }
}
