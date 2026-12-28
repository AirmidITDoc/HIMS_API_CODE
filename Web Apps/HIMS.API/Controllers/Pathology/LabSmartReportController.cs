using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.API.Extensions;
using HIMS.API.Models.Pathology;
using HIMS.Api.Models.Common;
using HIMS.Core;
using HIMS.Data.DTO.Pathology;
using HIMS.Services.Pathlogy;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.API.Controllers.Pathology
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public sealed class LabSmartReportController : BaseController
    {
        private readonly ILabSmartReportService _service;

        public LabSmartReportController(ILabSmartReportService service)
        {
            _service = service;
        }

        [HttpGet("candidates")]
        [Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.View)]
        [DontValidate]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse>> GetCandidates(
            [FromQuery] LabSmartReportCandidateQuery query,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status400BadRequest,
                    FirstModelError(),
                    null));

            if (query.FromDate.Date > query.ToDate.Date)
                return BadRequest(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status400BadRequest,
                    "From date must be on or before to date.",
                    null));

            if ((query.ToDate.Date - query.FromDate.Date).TotalDays > 366)
                return BadRequest(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status400BadRequest,
                    "The analytics date range cannot exceed 366 days.",
                    null));

            IReadOnlyList<LabSmartReportCandidateDto> candidates = await _service.GetCandidatesAsync(
                query.FromDate,
                query.ToDate,
                query.Uhid,
                query.PatientName,
                Context.UnitId,
                cancellationToken);

            return Ok(ApiResponseHelper.GenerateResponse(
                ApiStatusCode.Status200OK,
                "Approved pathology reports loaded.",
                candidates));
        }

        [HttpGet("results")]
        [Permission(PageCode = "ExternalInvestigation", Permission = PagePermission.View)]
        [DontValidate]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse>> GetResults(
            [FromQuery] LabSmartReportResultsQuery query,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status400BadRequest,
                    FirstModelError(),
                    null));

            long[] reportIds = query.ReportIds.Distinct().ToArray();
            if (reportIds.Any(id => id <= 0))
                return BadRequest(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status400BadRequest,
                    "All report identifiers must be positive integers.",
                    null));

            IReadOnlyList<LabSmartReportResultDto>? results = await _service.GetResultsAsync(
                reportIds,
                Context.UnitId,
                cancellationToken);
            if (results is null)
                return NotFound(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status404NotFound,
                    "One or more selected reports are unavailable in the authorized unit scope.",
                    null));

            return Ok(ApiResponseHelper.GenerateResponse(
                ApiStatusCode.Status200OK,
                "Approved pathology results loaded.",
                results));
        }

        private string FirstModelError() =>
            ModelState.Values
                .SelectMany(value => value.Errors)
                .Select(error => error.ErrorMessage)
                .FirstOrDefault(message => !string.IsNullOrWhiteSpace(message))
            ?? "Invalid smart-report request.";
    }
}
