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
    public class InstiPreferenceRepository : IInstiPreferenceRepository
    {
        private readonly AppDbContext _context;

        public InstiPreferenceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<InstiPreference>> GetAllAsync()
        {
            return await _context.InstiPreferences.ToListAsync();
        }
    }
}
