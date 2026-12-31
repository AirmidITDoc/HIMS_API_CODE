using Asp.Versioning;
using HIMS.Api.Controllers;
using HIMS.Api.Models.Common;
using HIMS.API.Extensions;
using HIMS.API.Models.DocumentManagement;
using HIMS.API.Utility;
using HIMS.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HIMS.API.Controllers.DocumentManagement
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1")]
    public sealed class DocumentIntelligenceController : BaseController
    {
        private readonly IDocumentIntelligenceService _service;

        public DocumentIntelligenceController(IDocumentIntelligenceService service)
        {
            _service = service;
        }

        [HttpGet("capabilities")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public ActionResult<ApiResponse> Capabilities(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return ApiResponseHelper.GenerateResponse(
                ApiStatusCode.Status200OK,
                "Document intelligence capabilities retrieved.",
                _service.GetCapabilities());
        }

        [HttpGet("worker-health")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ActionResult<ApiResponse>> WorkerHealth(CancellationToken cancellationToken)
        {
            var unavailable = await AvailabilityResultAsync(cancellationToken);
            if (unavailable != null)
                return unavailable;
            return ApiResponseHelper.GenerateResponse(
                ApiStatusCode.Status200OK,
                "Document intelligence worker health retrieved.",
                await _service.GetWorkerHealthAsync(cancellationToken));
        }

        [HttpGet("metadata-definitions")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ActionResult<ApiResponse>> MetadataDefinitions(
            long? categoryId, CancellationToken cancellationToken)
        {
            var unavailable = await AvailabilityResultAsync(cancellationToken);
            if (unavailable != null)
                return unavailable;

            var definitions = await _service.GetDefinitionsAsync(
                categoryId, Context.UnitId, Context.UnitId, cancellationToken);
            return ApiResponseHelper.GenerateResponse(
                ApiStatusCode.Status200OK,
                "Document metadata definitions retrieved.",
                definitions);
        }

        [HttpGet("documents/{documentId:long}/metadata")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ActionResult<ApiResponse>> Metadata(
            long documentId, long? versionId, CancellationToken cancellationToken)
        {
            var unavailable = await AvailabilityResultAsync(cancellationToken);
            if (unavailable != null)
                return unavailable;
            if (!await _service.DocumentExistsAsync(documentId, cancellationToken))
                return NotFound(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status404NotFound, "Document not found."));

            var metadata = await _service.GetMetadataAsync(documentId, versionId, cancellationToken);
            return ApiResponseHelper.GenerateResponse(
                ApiStatusCode.Status200OK, "Document metadata retrieved.", metadata);
        }

        [HttpGet("documents/{documentId:long}/versions")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ActionResult<ApiResponse>> Versions(
            long documentId, CancellationToken cancellationToken)
        {
            var unavailable = await AvailabilityResultAsync(cancellationToken);
            if (unavailable != null)
                return unavailable;
            if (!await _service.DocumentExistsAsync(documentId, cancellationToken))
                return NotFound(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status404NotFound, "Document not found."));

            var versions = await _service.GetVersionsAsync(documentId, cancellationToken);
            return ApiResponseHelper.GenerateResponse(
                ApiStatusCode.Status200OK, "Document versions retrieved.", versions);
        }

        [HttpGet("jobs/{jobId:long}")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ActionResult<ApiResponse>> Job(
            long jobId, CancellationToken cancellationToken)
        {
            var unavailable = await AvailabilityResultAsync(cancellationToken);
            if (unavailable != null)
                return unavailable;

            var job = await _service.GetJobAsync(jobId, cancellationToken);
            return job == null
                ? NotFound(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status404NotFound, "Document AI job not found."))
                : ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status200OK, "Document AI job retrieved.", job);
        }

        [HttpGet("processing-items/{processingItemId:long}/job")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ActionResult<ApiResponse>> ProcessingItemJob(
            long processingItemId, CancellationToken cancellationToken)
        {
            var unavailable = await AvailabilityResultAsync(cancellationToken);
            if (unavailable != null)
                return unavailable;
            var job = await _service.GetProcessingItemJobAsync(
                processingItemId, cancellationToken);
            return job == null
                ? NotFound(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status404NotFound,
                    "No document AI job exists for this processing item."))
                : ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status200OK, "Document AI job retrieved.", job);
        }

        [HttpGet("review/{processingItemId:long}")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ActionResult<ApiResponse>> Review(
            long processingItemId, CancellationToken cancellationToken)
        {
            var unavailable = await AvailabilityResultAsync(cancellationToken);
            if (unavailable != null)
                return unavailable;
            var review = await _service.GetReviewAsync(
                processingItemId, cancellationToken);
            return review == null
                ? NotFound(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status404NotFound,
                    "Document processing item not found."))
                : ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status200OK,
                    "Document review analysis retrieved.",
                    review);
        }

        [HttpPost("review/{processingItemId:long}/decision")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Edit)]
        public async Task<ActionResult<ApiResponse>> ReviewDecision(
            long processingItemId, [FromBody] ReviewDocumentDecisionRequest request,
            CancellationToken cancellationToken)
        {
            var unavailable = await AvailabilityResultAsync(cancellationToken);
            if (unavailable != null)
                return unavailable;
            try
            {
                var review = await _service.DecideReviewAsync(
                    processingItemId, request, CurrentUserId, CurrentUserName,
                    cancellationToken);
                return ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status200OK,
                    "Document AI review decision recorded.",
                    review);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status404NotFound, ex.Message));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status400BadRequest, ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status409Conflict, ex.Message));
            }
        }

        [HttpPost("documents/{processingItemId:long}/reanalyze")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Edit)]
        public async Task<ActionResult<ApiResponse>> Reanalyze(
            long processingItemId, CancellationToken cancellationToken)
        {
            var unavailable = await AvailabilityResultAsync(cancellationToken);
            if (unavailable != null)
                return unavailable;
            try
            {
                var review = await _service.ReanalyzeAsync(
                    processingItemId, CurrentUserId, CurrentUserName,
                    cancellationToken);
                return ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status200OK,
                    "Document reanalysis queued.",
                    review);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status404NotFound, ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status409Conflict, ex.Message));
            }
        }

        [HttpPost("documents/{documentId:long}/analyze")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Add)]
        public async Task<ActionResult<ApiResponse>> Analyze(
            long documentId, [FromBody] QueueDocumentAnalysisRequest? request,
            CancellationToken cancellationToken)
        {
            var unavailable = await AvailabilityResultAsync(cancellationToken);
            if (unavailable != null)
                return unavailable;
            try
            {
                var job = await _service.QueueAnalysisAsync(
                    documentId,
                    request ?? new QueueDocumentAnalysisRequest(),
                    CurrentUserId,
                    CurrentUserName,
                    cancellationToken);
                return StatusCode(202, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status202Accepted,
                    "Document analysis job queued. No inference is performed by this API.",
                    job));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status404NotFound, "Document not found."));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status400BadRequest, ex.Message));
            }
        }

        [HttpPost("jobs/{jobId:long}/retry")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Edit)]
        public async Task<ActionResult<ApiResponse>> Retry(
            long jobId, CancellationToken cancellationToken)
        {
            var unavailable = await AvailabilityResultAsync(cancellationToken);
            if (unavailable != null)
                return unavailable;
            try
            {
                var job = await _service.RetryJobAsync(
                    jobId, CurrentUserId, CurrentUserName, cancellationToken);
                return StatusCode(202, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status202Accepted, "Document AI job requeued.", job));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status404NotFound, "Document AI job not found."));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status409Conflict, ex.Message));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status400BadRequest, ex.Message));
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status409Conflict, "Document AI job was updated by another process."));
            }
        }

        [HttpPost("jobs/{jobId:long}/candidates/{candidateId:long}/review")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.Edit)]
        public async Task<ActionResult<ApiResponse>> ReviewCandidate(
            long jobId, long candidateId, [FromBody] ReviewDocumentAiCandidateRequest request,
            CancellationToken cancellationToken)
        {
            var unavailable = await AvailabilityResultAsync(cancellationToken);
            if (unavailable != null)
                return unavailable;
            if (request == null)
                return BadRequest(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status400BadRequest, "A review decision is required."));
            try
            {
                var job = await _service.ReviewCandidateAsync(
                    jobId, candidateId, request, CurrentUserId, CurrentUserName, cancellationToken);
                return ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status200OK,
                    request.Approve
                        ? "AI suggestion approved and assigned through the standard document workflow."
                        : "AI suggestion rejected.",
                    job);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status404NotFound, ex.Message));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status400BadRequest, ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status409Conflict, ex.Message));
            }
        }

        [HttpPost("questions")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ActionResult<ApiResponse>> Question(
            [FromBody] DocumentQuestionRequest request, CancellationToken cancellationToken)
        {
            var unavailable = await AvailabilityResultAsync(cancellationToken);
            if (unavailable != null)
                return unavailable;
            try
            {
                var answer = await _service.AskAsync(
                    request, Context.UnitId, cancellationToken);
                return ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status200OK, "Document answer retrieved.", answer);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status404NotFound, ex.Message));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status400BadRequest, ex.Message));
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable,
                    "The private document inference runtime is unavailable."));
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status504GatewayTimeout,
                    "The document inference request timed out."));
            }
        }

        [HttpPost("indexed-documents/search")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ActionResult<ApiResponse>> IndexedSearch(
            [FromBody] IndexedDocumentSearchRequest request,
            CancellationToken cancellationToken)
        {
            var unavailable = await AvailabilityResultAsync(cancellationToken);
            if (unavailable != null)
                return unavailable;
            try
            {
                return ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status200OK,
                    "Indexed document search completed.",
                    await _service.SearchAsync(
                        request, Context.UnitId, cancellationToken));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status400BadRequest, ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable, ex.Message));
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable,
                    "The private document inference runtime is unavailable."));
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status504GatewayTimeout,
                    "The document inference request timed out."));
            }
        }

        [HttpPost("indexed-documents/ask")]
        [Permission(PageCode = "DocumentCategory", Permission = PagePermission.View)]
        public async Task<ActionResult<ApiResponse>> IndexedAsk(
            [FromBody] DocumentQuestionRequest request,
            CancellationToken cancellationToken)
        {
            var unavailable = await AvailabilityResultAsync(cancellationToken);
            if (unavailable != null)
                return unavailable;
            try
            {
                return ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status200OK,
                    "Document answer retrieved.",
                    await _service.AskAsync(
                        request, Context.UnitId, cancellationToken));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status404NotFound, ex.Message));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status400BadRequest, ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable, ex.Message));
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status503ServiceUnavailable,
                    "The private document inference runtime is unavailable."));
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, ApiResponseHelper.GenerateResponse(
                    ApiStatusCode.Status504GatewayTimeout,
                    "The document inference request timed out."));
            }
        }

        private async Task<ActionResult<ApiResponse>?> AvailabilityResultAsync(
            CancellationToken cancellationToken)
        {
            if (!_service.IsAvailable)
                return Unavailable("Disabled", "DOCUMENT_INTELLIGENCE_DISABLED", _service.UnavailableMessage);
            if (!await _service.HasSchemaAsync(cancellationToken))
                return Unavailable(
                    "Unavailable",
                    "DOCUMENT_INTELLIGENCE_SCHEMA_REQUIRED",
                    "Document intelligence database migration is required.");
            return null;
        }

        private ActionResult<ApiResponse> Unavailable(string state, string code, string message) =>
            StatusCode(503, ApiResponseHelper.GenerateResponse(
                ApiStatusCode.Status503ServiceUnavailable,
                message,
                new DocumentIntelligenceUnavailableResponse(
                    state, code, message, HttpContext.TraceIdentifier)));
    }
}
