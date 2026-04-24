using Acme.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Application.Interfaces
{
    public interface IInstiPreferenceRepository
    {
        Task<List<InstiPreference>> GetAllAsync();
    }
}
