using Microsoft.Extensions.Options;
using System.Net;

namespace HIMS.API.Infrastructure
{
    public sealed class DocumentIntelligenceOptions
    {
        public const string SectionName = "DocumentIntelligence";

        public bool Enabled { get; set; }
        public bool DefaultEnabled { get; set; } = true;
        public string ConfigurationVersion { get; set; } = "foundation-1";
        public string ProcessingMode { get; set; } = "Off";
        public DocumentIntelligenceWorkerOptions Worker { get; set; } = new();
        public DocumentIntelligenceModelOptions Models { get; set; } = new();
        public List<string> SupportedLanguages { get; set; } = new() { "en", "hi", "mr" };
        public List<DocumentAiProfileOptions> IdentityProfiles { get; set; } =
            DocumentAiProfileDefaults.Create();
        public DocumentIntelligenceCompletenessOptions Completeness { get; set; } = new();
        public DocumentIntelligenceLimitOptions Limits { get; set; } = new();
    }

    public sealed class DocumentIntelligenceWorkerOptions
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string CredentialReference { get; set; } = string.Empty;
        public string QueueName { get; set; } = "document-ai";
        public int HealthTimeoutSeconds { get; set; } = 10;
        public int PollSeconds { get; set; } = 3;
        public int LeaseSeconds { get; set; } = 120;
        public List<string> AllowedHosts { get; set; } = new() { "localhost", "127.0.0.1" };
    }

    public sealed class DocumentIntelligenceModelOptions
    {
        public string Ocr { get; set; } = string.Empty;
        public string Classification { get; set; } = string.Empty;
        public string Extraction { get; set; } = string.Empty;
        public string Vision { get; set; } = string.Empty;
        public string Embedding { get; set; } = string.Empty;
    }

    public sealed class DocumentAiProfileOptions
    {
        public string Name { get; set; } = string.Empty;
        public string DocumentLabel { get; set; } = string.Empty;
        public List<string> RequiredFields { get; set; } = new();
        public List<string> OptionalFields { get; set; } = new();
    }

    public static class DocumentAiProfileDefaults
    {
        public static List<DocumentAiProfileOptions> Create() => new()
        {
            new() { Name = "Aadhaar", DocumentLabel = "Aadhaar Card", RequiredFields = new() { "name", "aadhaarNumber", "dateOfBirth" }, OptionalFields = new() { "address", "gender" } },
            new() { Name = "PAN", DocumentLabel = "PAN Card", RequiredFields = new() { "name", "panNumber" }, OptionalFields = new() { "dateOfBirth", "fatherName" } },
            new() { Name = "ABHA", DocumentLabel = "ABHA Card", RequiredFields = new() { "name", "abhaNumber" }, OptionalFields = new() { "dateOfBirth", "mobile", "address", "abhaAddress" } },
            new() { Name = "DrivingLicence", DocumentLabel = "Driving Licence", RequiredFields = new() { "name", "drivingLicenceNumber", "dateOfBirth" }, OptionalFields = new() { "address", "mobile" } },
            new() { Name = "Passport", DocumentLabel = "Passport", RequiredFields = new() { "name", "passportNumber", "dateOfBirth" }, OptionalFields = new() { "nationality", "expiryDate" } },
            new() { Name = "VoterID", DocumentLabel = "Voter ID", RequiredFields = new() { "name", "voterIdNumber" }, OptionalFields = new() { "dateOfBirth", "address", "mobile" } },
            new() { Name = "InsuranceCard", DocumentLabel = "Insurance Card", RequiredFields = new() { "name", "policyNumber" }, OptionalFields = new() { "memberId", "dateOfBirth", "mobile" } },
            new() { Name = "HospitalID", DocumentLabel = "Hospital ID / Sticker", RequiredFields = new() { "name", "uhid" }, OptionalFields = new() { "registrationNumber", "visitNumber", "mobile", "dateOfBirth" } }
        };
    }

    public sealed class DocumentIntelligenceCompletenessOptions
    {
        public int MinimumRequiredIdentityFields { get; set; } = 2;
        public int MinimumReviewConfidence { get; set; } = 60;
        public bool RequireNameWithDobOrIdentifier { get; set; } = true;
    }

    public sealed class DocumentIntelligenceLimitOptions
    {
        public long MaxFileBytes { get; set; } = 100L * 1024 * 1024;
        public int MaxPages { get; set; } = 200;
        public int MaxRetryAttempts { get; set; } = 3;
        public int QueuePriority { get; set; } = 100;
    }

    public sealed class DocumentIntelligenceOptionsValidator : IValidateOptions<DocumentIntelligenceOptions>
    {
        private static readonly HashSet<string> Modes = new(StringComparer.OrdinalIgnoreCase)
        {
            "Off", "ReviewOnly", "Suggest"
        };

        public ValidateOptionsResult Validate(string name, DocumentIntelligenceOptions options)
        {
            var errors = GetErrors(options);
            return errors.Count == 0
                ? ValidateOptionsResult.Success
                : ValidateOptionsResult.Fail(errors);
        }

        public static IReadOnlyList<string> GetErrors(DocumentIntelligenceOptions options)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(options.ConfigurationVersion))
                errors.Add("ConfigurationVersion is required.");
            if (!Modes.Contains(options.ProcessingMode ?? string.Empty))
                errors.Add("ProcessingMode must be Off, ReviewOnly, or Suggest. Auto-merge modes are not supported.");
            if (options.Limits.MaxFileBytes <= 0 || options.Limits.MaxFileBytes > 2_147_483_648L)
                errors.Add("Limits.MaxFileBytes must be between 1 and 2147483648.");
            if (options.Limits.MaxPages <= 0 || options.Limits.MaxPages > 10000)
                errors.Add("Limits.MaxPages must be between 1 and 10000.");
            if (options.Limits.MaxRetryAttempts < 0 || options.Limits.MaxRetryAttempts > 20)
                errors.Add("Limits.MaxRetryAttempts must be between 0 and 20.");

            if (!options.Enabled)
                return errors;

            if (!Uri.TryCreate(options.Worker.BaseUrl, UriKind.Absolute, out var workerUri) ||
                (workerUri.Scheme != Uri.UriSchemeHttp && workerUri.Scheme != Uri.UriSchemeHttps) ||
                !IsPrivateOrAllowed(workerUri.Host, options.Worker.AllowedHosts))
                errors.Add("Worker.BaseUrl must be an allow-listed private HTTP(S) endpoint when enabled.");
            if (string.IsNullOrWhiteSpace(options.Worker.CredentialReference))
                errors.Add("Worker.CredentialReference is required when enabled.");
            if (string.IsNullOrWhiteSpace(options.Worker.QueueName))
                errors.Add("Worker.QueueName is required when enabled.");
            if (options.Worker.HealthTimeoutSeconds <= 0 || options.Worker.HealthTimeoutSeconds > 300)
                errors.Add("Worker.HealthTimeoutSeconds must be between 1 and 300.");
            if (string.IsNullOrWhiteSpace(options.Models.Ocr))
                errors.Add("Models.Ocr is required when enabled.");
            if (string.IsNullOrWhiteSpace(options.Models.Extraction))
                errors.Add("Models.Extraction is required when enabled.");
            if (string.IsNullOrWhiteSpace(options.Models.Embedding))
                errors.Add("Models.Embedding is required when enabled.");
            if (options.SupportedLanguages == null || options.SupportedLanguages.Count == 0)
                errors.Add("At least one supported language is required when enabled.");

            return errors;
        }

        public static bool IsPrivateOrAllowed(string host, IEnumerable<string>? allowedHosts)
        {
            if (allowedHosts?.Any(item => item.Equals(host, StringComparison.OrdinalIgnoreCase)) == true)
                return true;
            if (!IPAddress.TryParse(host, out var address))
                return false;
            var bytes = address.GetAddressBytes();
            if (IPAddress.IsLoopback(address)) return true;
            return bytes.Length == 4 &&
                (bytes[0] == 10 ||
                 (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) ||
                 (bytes[0] == 192 && bytes[1] == 168) ||
                 (bytes[0] == 169 && bytes[1] == 254));
        }
    }

    public sealed class DocumentIntelligenceConfigurationState
    {
        public DocumentIntelligenceConfigurationState(
            IOptions<DocumentIntelligenceOptions> options,
            DocumentIntelligenceOptionsValidator validator)
        {
            Options = options.Value;
            Errors = DocumentIntelligenceOptionsValidator.GetErrors(Options);
            var validation = validator.Validate(Microsoft.Extensions.Options.Options.DefaultName, Options);
            Enabled = Options.Enabled;
            Available = Enabled && validation.Succeeded;
            Status = !Enabled ? "Disabled" : Available ? "Configured" : "Unavailable";
            Message = !Enabled
                ? "Document intelligence is disabled. Existing document workflows remain available."
                : Available
                    ? "Document intelligence foundation is configured."
                    : string.Join(" ", Errors);
        }

        public DocumentIntelligenceOptions Options { get; }
        public bool Enabled { get; }
        public bool Available { get; }
        public string Status { get; }
        public string Message { get; }
        public IReadOnlyList<string> Errors { get; }
    }

    public sealed class DocumentIntelligenceStartupValidator : IHostedService
    {
        private readonly DocumentIntelligenceConfigurationState _state;
        private readonly ILogger<DocumentIntelligenceStartupValidator> _logger;

        public DocumentIntelligenceStartupValidator(
            DocumentIntelligenceConfigurationState state,
            ILogger<DocumentIntelligenceStartupValidator> logger)
        {
            _state = state;
            _logger = logger;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            if (_state.Available)
            {
                _logger.LogInformation(
                    "Document intelligence foundation is configured with configuration version {ConfigurationVersion}.",
                    _state.Options.ConfigurationVersion);
            }
            else
            {
                _logger.LogWarning(
                    "Document intelligence is {Status}. Validation errors: {ValidationErrors}",
                    _state.Status,
                    _state.Errors);
            }

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
