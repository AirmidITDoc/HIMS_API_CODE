using Microsoft.Extensions.Configuration;

namespace HIMS.Core.Domain.Common
{
    public static class AppSettings
    {
        public static AppSettingsDto Settings { get; private set; }

        public static void Initialize(IConfiguration configuration)
        {
            Settings = configuration.Get<AppSettingsDto>();
        }
    }
    public class AppSettingsDto
    {
        public string CONNECTION_STRING { get; set; }
        // default off when missing from configuration
        public bool AuditLoggingEnabled { get; set; } = false;
        public string CorsAllowUrls { get; set; }
        public string SwaggerUrl { get; set; }
        public string BaseUrl { get; set; }
        public string PdfFontPath { get; set; }
        public string StorageBaseUrl { get; set; }
        public string StorageBasePathWhatsApp { get; set; }
        public string StorageBasePathMISReports { get; set; }
        public string DocumentStorageBasePath { get; set; }
        public string PdfTemplatePath { get; set; }

        public AuthenticationSettings AuthenticationSettings { get; set; }
        public AESSecurityKeys AESSecurityKeys { get; set; }
        public Licence Licence { get; set; }
        public MPesa MPesa { get; set; }
        public RisApiSettings RisApi { get; set; }
        public HmisApiSettings HmisApi { get; set; }
    }
    public class AuthenticationSettings
    {
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
    }
    public class AESSecurityKeys
    {
        public string key { get; set; }
        public string iv { get; set; }
    }
    public class Licence
    {
        public string ApiKey { get; set; }
        public string ApiSecret { get; set; }
    }
    public class MPesa
    {
        public string Key { get; set; }
        public string Secret { get; set; }
        public string ShortCode { get; set; }
        public string AccessTokenUrl { get; set; }
        public string ConfirmationUrl { get; set; }
        public string ValidationUrl { get; set; }
        public string BusinessShortCode { get; set; }
        public string PassKey { get; set; }
        public string RegisterUrl { get; set; }
        public string StkPushUrl { get; set; }
        public string TransactionType { get; set; }
        public string ResponseType { get; set; }
    }
    public class RisApiSettings
    {
        public string BaseUrl { get; set; } = string.Empty;
        public RisEndpoints Endpoints { get; set; } = new();
        public RisCredentials Credentials { get; set; } = new();
        public int TokenExpiryDays { get; set; } = 30;
    }

    public class RisEndpoints
    {
        public string Auth { get; set; } = string.Empty;
        public string RadiologyOrder { get; set; } = string.Empty;
        public string PatientPreviousReports { get; set; } = string.Empty;
    }

    public class RisCredentials
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class HmisApiSettings
    {
        public string SendReportEndpoint { get; set; } = string.Empty;
        public string SendReportShareStatusEndpoint { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }

}
