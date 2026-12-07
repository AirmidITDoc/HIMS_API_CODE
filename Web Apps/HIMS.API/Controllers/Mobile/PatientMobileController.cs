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
            var genders = await GetGendersAsync();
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
    }
}
