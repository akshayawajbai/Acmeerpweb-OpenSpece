using Acme.Application.DTOs;
using Acme.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Application.Features.InstiPreference
{
    public class InstiPreferenceService
    {
        private readonly IInstiPreferenceRepository _repo;

        public InstiPreferenceService(IInstiPreferenceRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<InstiPreferenceDto>> GetAll()
        {
            var data = await _repo.GetAllAsync();

            return data.Select(x => new InstiPreferenceDto
            {
                societyName = x.SocietyName,
                regNo = x.RegNo,
                contactPerson = x.ContactPerson,
                address = x.Address,
                phone = x.Phone
            }).ToList();
        }
    }
}
