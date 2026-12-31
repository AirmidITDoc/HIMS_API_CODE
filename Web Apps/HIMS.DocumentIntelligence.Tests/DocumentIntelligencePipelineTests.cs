using HIMS.API.Infrastructure;
using HIMS.API.Models.DocumentManagement;
using HIMS.API.Utility;
using HIMS.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Moq;
using System.Text.Json;
using Xunit;

namespace HIMS.DocumentIntelligence.Tests;

public sealed class DocumentIntelligencePipelineTests
{
    [Fact]
    public void Capabilities_match_angular_subset_and_top_level_profile_contract()
    {
        using var context = NewContext();
        var service = CreateService(context, Mock.Of<IDocumentProcessingService>());

        var capabilities = service.GetCapabilities();
        var json = JsonSerializer.Serialize(capabilities, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        using var parsed = JsonDocument.Parse(json);
        var root = parsed.RootElement;

        Assert.Equal("1.0", root.GetProperty("contractVersion").GetString());
        Assert.Equal("foundation", root.GetProperty("phase").GetString());
        Assert.Equal(
            new[]
            {
                "bulk-identification", "review-analysis", "review-approval",
                "reanalysis", "indexed-search", "document-qa"
            },
            root.GetProperty("features").EnumerateArray()
                .Select(value => value.GetString()).ToArray());
        Assert.Equal(
            new[]
            {
                "Aadhaar", "PAN", "ABHA", "DrivingLicence", "Passport",
                "VoterID", "InsuranceCard", "HospitalID"
            },
            root.GetProperty("identityProfiles").EnumerateArray()
                .Select(value => value.GetProperty("id").GetString()).ToArray());
        Assert.Equal(
            new[] { "en", "hi", "mr" },
            root.GetProperty("languages").EnumerateArray()
                .Select(value => value.GetString()).ToArray());
        Assert.DoesNotContain("version-comparison", json);
        Assert.DoesNotContain("redaction", json);
        Assert.DoesNotContain("release", json);
        Assert.DoesNotContain("archive", json);
        Assert.DoesNotContain("\"profiles\"", json);
    }

    [Fact]
    public void Sticker_only_is_authoritative_and_only_no_sticker_queues_ai()
    {
        var batch = new DocumentProcessingBatch { IdentificationMode = "StickerOnly" };
        var item = ReviewItem();
        Assert.False(DocumentAiWorkflowRules.ShouldQueueIdentitySuggestion(batch, item));

        batch.IdentificationMode = "AiSuggest";
        Assert.True(DocumentAiWorkflowRules.ShouldQueueIdentitySuggestion(batch, item));
        item.DocumentTrackingId = "INVALID";
        item.ErrorMessage = "Tracking ID INVALID was not found.";
        Assert.True(DocumentAiWorkflowRules.ShouldQueueIdentitySuggestion(batch, item));
        item.ErrorMessage = "Duplicate document.";
        Assert.False(DocumentAiWorkflowRules.ShouldQueueIdentitySuggestion(batch, item));
    }

    [Fact]
    public void Candidate_score_is_clamped_to_database_constraint()
    {
        Assert.Equal(
            1000m,
            HIMS.DocumentIntelligenceWorker.DocumentAiJobProcessor
                .ClampPersistedScore(2750m));
        Assert.Equal(
            0m,
            HIMS.DocumentIntelligenceWorker.DocumentAiJobProcessor
                .ClampPersistedScore(-1m));
    }

    [Fact]
    public void Sensitive_identity_values_are_masked()
    {
        var value = SensitiveDataMasker.Mask(
            "Aadhaar 1234 5678 9012 PAN ABCDE1234F Mobile 9876543210");
        Assert.DoesNotContain("123456789012", value.Replace(" ", ""));
        Assert.DoesNotContain("ABCDE1234F", value);
        Assert.DoesNotContain("9876543210", value);
    }

    [Fact]
    public async Task Suggested_candidate_requires_manual_approval_before_assignment()
    {
        await using var context = NewContext();
        var item = ReviewItem();
        item.BatchId = 1;
        var batch = new DocumentProcessingBatch
        {
            Id = 1, BatchNumber = "BATCH-1", UploadedByName = "reviewer",
            IdentificationMode = "AiSuggest", ProcessingLevel = "Moderate",
            DuplicateAction = "Skip", Source = "Upload", Status = "ReviewRequired"
        };
        item.Batch = batch;
        var job = new DocumentAiJob
        {
            Id = 7, ProcessingItem = item, ProcessingItemId = 10, JobType = "IdentitySuggestion",
            QueueName = "document-ai", Status = "Completed", Stage = "AwaitingReview",
            ConfigurationVersion = "test", RequestedDate = DateTime.UtcNow,
            RequestedById = 1, RequestedByName = "reviewer", ReviewState = "Ready",
            RowVersion = Array.Empty<byte>()
        };
        var candidate = new DocumentAiCandidate
        {
            Id = 20, Job = job, JobId = 7, Rank = 1, PatientId = 33, AdmissionId = 44,
            PatientName = "Asha Patil", RegistrationNo = "UHID-33", Score = 1000,
            EvidenceJson = "[{\"field\":\"uhid\",\"match\":\"exact\"}]",
            Status = "Suggested", CreatedDate = DateTime.UtcNow
        };
        job.Candidates.Add(candidate);
        context.DocumentProcessingBatches.Add(batch);
        context.DocumentProcessingItems.Add(item);
        context.DocumentAiJobs.Add(job);
        context.DocumentAiCandidates.Add(candidate);
        await context.SaveChangesAsync();

        var processing = new Mock<IDocumentProcessingService>();
        processing.Setup(service => service.ReassignAsync(
                10, It.IsAny<DocumentReassignmentRequest>(), 9, "Approver"))
            .Callback(() =>
            {
                item.DocumentId = 99;
                item.Status = "Completed";
                context.SaveChanges();
            })
            .ReturnsAsync(new ReviewDocumentResponse { Id = 10, Status = "Completed" });
        var service = CreateService(context, processing.Object);
        Assert.Null(item.DocumentId);
        await Assert.ThrowsAsync<ArgumentException>(() => service.DecideReviewAsync(
            10,
            new ReviewDocumentDecisionRequest
            {
                Decision = "approve",
                CandidateId = 20
            },
            9, "Approver", CancellationToken.None));

        var review = await service.GetReviewAsync(10, CancellationToken.None);
        Assert.NotNull(review);
        Assert.Equal(100m, review!.PatientCandidates![0].Confidence);
        Assert.Equal(100m, review.VisitCandidates![0].Confidence);

        var result = await service.DecideReviewAsync(
            10,
            new ReviewDocumentDecisionRequest
            {
                Decision = "approve",
                CandidateId = 20,
                JobId = "7",
                CategoryId = 5
            },
            9, "Approver", CancellationToken.None);

        Assert.Equal("Approved", result.ApprovalStatus);
        Assert.Equal(99, item.DocumentId);
        processing.Verify(service => service.ReassignAsync(
            10, It.IsAny<DocumentReassignmentRequest>(), 9, "Approver"), Times.Once);
    }

    [Fact]
    public async Task Reanalysis_reuses_and_safely_resets_identity_job()
    {
        await using var context = NewContext();
        var batch = new DocumentProcessingBatch
        {
            Id = 1, BatchNumber = "BATCH-RE", UploadedByName = "reviewer",
            IdentificationMode = "AiSuggest", AiProfile = "HospitalID",
            LanguagesJson = "[\"en\",\"hi\"]", ProcessingLevel = "Moderate",
            DuplicateAction = "Skip", Source = "Upload", Status = "ReviewRequired"
        };
        var item = ReviewItem();
        item.BatchId = batch.Id;
        item.Batch = batch;
        var job = new DocumentAiJob
        {
            Id = 71, ProcessingItemId = item.Id, ProcessingItem = item,
            JobType = "IdentitySuggestion", QueueName = "document-ai",
            Status = "Failed", Stage = "Failed", Attempts = 2,
            ConfigurationVersion = "old", LastErrorCode = "OLLAMA_UNAVAILABLE",
            RequestedDate = DateTime.UtcNow.AddMinutes(-5), RequestedById = 1,
            RequestedByName = "reviewer", ReviewState = "Rejected",
            RowVersion = Array.Empty<byte>()
        };
        job.PageResults.Add(new DocumentAiPageResult
        {
            Job = job, JobId = job.Id, PageNumber = 1, OcrText = "old",
            Confidence = 10, ModelName = "old", ConfigurationVersion = "old",
            CreatedDate = DateTime.UtcNow
        });
        context.DocumentProcessingBatches.Add(batch);
        context.DocumentProcessingItems.Add(item);
        context.DocumentAiJobs.Add(job);
        await context.SaveChangesAsync();

        var service = CreateService(context, Mock.Of<IDocumentProcessingService>());
        var review = await service.ReanalyzeAsync(
            item.Id, 9, "Approver", CancellationToken.None);

        Assert.Equal("Queued", job.Status);
        Assert.Equal("Pending", job.Stage);
        Assert.Equal(0, job.Attempts);
        Assert.Equal("Pending", review.ApprovalStatus);
        Assert.Empty(job.PageResults);
        Assert.Equal(item.Id, review.Id);
    }

    [Fact]
    public async Task Reject_decision_records_audit_without_assignment()
    {
        await using var context = NewContext();
        var batch = new DocumentProcessingBatch
        {
            Id = 2, BatchNumber = "BATCH-REJECT", UploadedByName = "reviewer",
            IdentificationMode = "AiSuggest", ProcessingLevel = "Moderate",
            DuplicateAction = "Skip", Source = "Upload", Status = "ReviewRequired"
        };
        var item = ReviewItem();
        item.BatchId = batch.Id;
        item.Batch = batch;
        var job = new DocumentAiJob
        {
            Id = 72, ProcessingItemId = item.Id, ProcessingItem = item,
            JobType = "IdentitySuggestion", QueueName = "document-ai",
            Status = "Completed", Stage = "AwaitingReview",
            ConfigurationVersion = "test", RequestedDate = DateTime.UtcNow,
            RequestedById = 1, RequestedByName = "reviewer",
            ReviewState = "Ready", RowVersion = Array.Empty<byte>()
        };
        context.DocumentProcessingBatches.Add(batch);
        context.DocumentProcessingItems.Add(item);
        context.DocumentAiJobs.Add(job);
        await context.SaveChangesAsync();
        var processing = new Mock<IDocumentProcessingService>();
        var service = CreateService(context, processing.Object);

        var review = await service.DecideReviewAsync(
            item.Id,
            new ReviewDocumentDecisionRequest
            {
                Decision = "reject",
                Reason = "No supported identity match"
            },
            9, "Reviewer", CancellationToken.None);

        Assert.Equal("Rejected", review.ApprovalStatus);
        Assert.Null(item.DocumentId);
        Assert.Contains(context.DocumentAuditLogs,
            audit => audit.Action == "DocumentAiCandidateRejected");
        processing.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Qa_returns_only_authorized_citations()
    {
        await using var context = NewContext();
        var otherAdmission = new Admission { AdmissionId = 2, HospitalId = 8 };
        var ownAdmission = new Admission { AdmissionId = 1, HospitalId = 7 };
        var ownDocument = new DocumentFile
        {
            Id = 101, AdmissionId = 1, Admission = ownAdmission, DocCatId = 1,
            OrgFileName = "own.pdf", SavedFileName = "own.pdf", DocNo = "D1",
            FileKind = "pdf", FileSize = "10", IsActive = true
        };
        var otherDocument = new DocumentFile
        {
            Id = 202, AdmissionId = 2, Admission = otherAdmission, DocCatId = 1,
            OrgFileName = "other.pdf", SavedFileName = "other.pdf", DocNo = "D2",
            FileKind = "pdf", FileSize = "10", IsActive = true
        };
        context.DocumentFiles.AddRange(ownDocument, otherDocument);
        context.DocumentAiJobs.AddRange(
            JobFor(11, 101), JobFor(12, 202));
        context.DocumentAiChunks.AddRange(
            ChunkFor(11, 101, "own-citation", "authorized diagnosis"),
            ChunkFor(12, 202, "other-citation", "private diagnosis"));
        await context.SaveChangesAsync();

        var service = CreateService(context, Mock.Of<IDocumentProcessingService>());
        var answer = await service.AskAsync(new DocumentQuestionRequest
        {
            Question = "diagnosis", TopK = 5
        }, 7, CancellationToken.None);

        Assert.True(answer.EvidenceFound);
        Assert.All(answer.Citations, citation => Assert.Equal(101, citation.DocumentId));
        Assert.DoesNotContain(answer.Citations, citation => citation.DocumentId == 202);

        var search = await service.SearchAsync(
            new IndexedDocumentSearchRequest
            {
                Query = "diagnosis",
                Page = 1,
                PageSize = 10
            },
            7, CancellationToken.None);
        Assert.Equal(1, search.TotalCount);
        Assert.Single(search.Items);
        Assert.Equal(101, search.Items[0].DocumentId);
        Assert.All(search.Items[0].Citations,
            citation => Assert.Equal(101, citation.DocumentId));
    }

    private static DocumentIntelligenceService CreateService(
        HIMSDbContext context, IDocumentProcessingService processing) =>
        new(context, new DocumentIntelligenceConfigurationState(
            Options.Create(new DocumentIntelligenceOptions
            {
                Enabled = true, ProcessingMode = "Suggest",
                Worker = new DocumentIntelligenceWorkerOptions
                {
                    BaseUrl = "http://127.0.0.1:11434",
                    CredentialReference = "local-private",
                    QueueName = "document-ai"
                },
                Models = new DocumentIntelligenceModelOptions
                {
                    Ocr = "vision", Extraction = "vision", Embedding = "embed"
                }
            }), new DocumentIntelligenceOptionsValidator()), processing, new GroundedFakeOllama());

    private static HIMSDbContext NewContext() =>
        new(new DbContextOptionsBuilder<HIMSDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private static DocumentProcessingItem ReviewItem() =>
        new()
        {
            Id = 10, FileName = "scan.pdf", FileSize = 100, Status = "ReviewRequired",
            Identification = "Pending", ProcessingLevel = "Moderate",
            ErrorMessage = "No QR code or barcode sticker was found on this document.",
            PhysicalStoragePath = "scan.pdf"
        };

    private static DocumentAiJob JobFor(long id, long documentId) =>
        new()
        {
            Id = id, DocumentId = documentId, JobType = "Analyze", QueueName = "document-ai",
            Status = "Completed", Stage = "Completed", ConfigurationVersion = "test",
            RequestedDate = DateTime.UtcNow, RequestedById = 1, RequestedByName = "tester",
            ReviewState = "Approved", ReviewedDate = DateTime.UtcNow,
            RowVersion = Array.Empty<byte>()
        };

    private static DocumentAiChunk ChunkFor(long jobId, long documentId, string citation, string text) =>
        new()
        {
            JobId = jobId, DocumentId = documentId,             PageNumber = 1, ChunkIndex = 0,
            Text = text, EmbeddingJson = "[1.0,0.0]", EmbeddingDimensions = 2,
            EmbeddingModel = "embed", Citation = citation, CreatedDate = DateTime.UtcNow
        };
}

internal sealed class GroundedFakeOllama : IDocumentIntelligenceOllamaClient
{
    public Task<IReadOnlyList<float>> EmbedAsync(string text, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<float>>(new[] { 1f, 0f });
    public Task<string> AnswerAsync(
        string question, string evidence, CancellationToken cancellationToken) =>
        Task.FromResult(evidence.Contains("[own-citation]")
            ? "[own-citation] authorized diagnosis"
            : "No evidence");
    public Task<bool> IsHealthyAsync(CancellationToken cancellationToken) =>
        Task.FromResult(true);
}
