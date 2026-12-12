using Asp.Versioning;
using HIMS.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HIMS.API.Controllers.Mobile
{
    [Route("api/v{version:apiVersion}/mobile/patient")]
    [ApiController]
    [ApiVersion("1")]
    public sealed class PatientMobileController : ControllerBase
    {
        private readonly HIMSDbContext _db;

        public PatientMobileController(HIMSDbContext db)
        {
            _db = db;
        }

        [HttpGet("signup-options")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSignupOptions()
        {
            var prefixes = await GetPrefixesAsync();
            var genders = await GetGendersAsync();;
            return Ok(new
            {
                statusCode = 200,
                message = "Patient signup options retrieved successfully.",
                data = new
                {
                    prefixes,
                    genders
                }
            });
        }
        [HttpGet("dropdown/city")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCitie()
        {
            var cities = await GetCitiesAsync();

            return Ok(new
            {
                statusCode = 200,
                message = "Cities retrieved successfully.",
                data = cities
            });
        }
        [HttpGet("dropdown/State")]
        [AllowAnonymous]
        public async Task<IActionResult> GetState()
        {
            var cities = await GetStateAsync();

            return Ok(new
            {
                statusCode = 200,
                message = "Cities retrieved successfully.",
                data = cities
            });
        }
        [HttpGet("prefixes")]
        [AllowAnonymous]
        public async Task<IActionResult> GetPrefixes()
        {
            return Ok(new
            {
                statusCode = 200,
                message = "Patient prefixes retrieved successfully.",
                data = await GetPrefixesAsync()
            });
        }

        [HttpGet("genders")]
        [AllowAnonymous]
        public async Task<IActionResult> GetGenders()
        {
            return Ok(new
            {
                statusCode = 200,
                message = "Patient genders retrieved successfully.",
                data = await GetGendersAsync()
            });
        }
        [HttpGet("cities")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCities()
        {
            return Ok(new
            {
                statusCode = 200,
                message = "Patient cities retrieved successfully.",
                data = await GetCitiesAsync()
            });
        }

        private async Task<List<object>> GetPrefixesAsync()
        {
            var prefixes = await _db.DbPrefixMasters
                .AsNoTracking()
                .Where(prefix => prefix.IsActive == true &&
                                 prefix.PrefixName != null)
                .OrderBy(prefix => prefix.PrefixId)
                .Select(prefix => new
                {
                    prefixId = prefix.PrefixId,
                    sexId = prefix.SexId,
                    prefixName = prefix.PrefixName
                })
                .ToListAsync();
            return prefixes.Cast<object>().ToList();
        }

        private async Task<List<object>> GetGendersAsync()
        {
            var genders = await _db.DbGenderMasters
                .AsNoTracking()
                .Where(gender => gender.IsActive == true &&
                                 gender.GenderName != null)
                .OrderBy(gender => gender.GenderId)
                .Select(gender => new
                {
                    genderId = gender.GenderId,
                    genderName = gender.GenderName
                })
                .ToListAsync();
            return genders.Cast<object>().ToList();
        }
        private async Task<List<object>> GetCitiesAsync()
        {
            var cities = await _db.MCityMasters
                .AsNoTracking()
                .Where(city => city.IsActive == true &&
                               city.CityName != null)
                .OrderBy(city => city.CityName)
                .Select(city => new
                {
                    value = city.CityId,
                    text = city.CityName
                })
                .ToListAsync();

            return cities.Cast<object>().ToList();
        }


        private async Task<List<object>> GetStateAsync()
        {
            var cities = await (
                from city in _db.MCityMasters.AsNoTracking()
                join state in _db.MStateMasters.AsNoTracking()
                    on city.StateId equals state.StateId into stateGroup
                from state in stateGroup.DefaultIfEmpty()

                join country in _db.MCountryMasters.AsNoTracking()
                    on state.CountryId equals country.CountryId into countryGroup
                from country in countryGroup.DefaultIfEmpty()

                select new
                {
                    value = city.CityId,
                    text = city.CityName,
                    StateName = state != null ? state.StateName : null,
                    StateId = state != null ? state.StateId : (long?)null,
                    CountryId = country != null ? country.CountryId : (long?)null,
                    CountryName = country != null ? country.CountryName : null
                }
            ).ToListAsync();

            return cities.Cast<object>().ToList();
        }
    }
}
