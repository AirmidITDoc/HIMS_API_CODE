using Asp.Versioning;
using AutoMapper;
using FluentValidation.AspNetCore;
using HIMS.ABHA;
using HIMS.ABHA.Helper;
using HIMS.ABHA.Interface;
using HIMS.ABHA.Services;
using HIMS.API.Extensions;
using HIMS.API.Hubs;
using HIMS.API.Infrastructure;
using HIMS.API.Security;
using HIMS.API.Utility;
using HIMS.Core;
using HIMS.Core.Domain.Common;
using HIMS.Core.Infrastructure;
using HIMS.Data.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Polly;
using Polly.Extensions.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Security.Cryptography;
using WkHtmlToPdfDotNet;
using WkHtmlToPdfDotNet.Contracts;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

string? connectionString = builder.Configuration["CONNECTION_STRING"]
    ?? builder.Configuration.GetConnectionString("Hims");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException(
        $"CONNECTION_STRING is not configured. Expected appsettings.json in '{builder.Environment.ContentRootPath}' " +
        "or the CONNECTION_STRING/ConnectionStrings__Hims environment variable.");
builder.Configuration["CONNECTION_STRING"] = connectionString;

AppSettings.Initialize(builder.Configuration);
string? encryptionKey = Environment.GetEnvironmentVariable("HIMS_ENCRYPTION_KEY") ??
    builder.Configuration["EncryptionKey"];
// SecurityKeys uses a deterministic local UAT fallback when the key is null or empty.
SecurityKeys.Configure(encryptionKey);

// Add services to the container.
ConfigurationManager Configuration = builder.Configuration;
ConfigurationHelper.Initialize(Configuration);
builder.Services.AddSignalR();
builder.Services.AddControllers();
builder.Services.AddOptions<DocumentIntelligenceOptions>()
    .Bind(builder.Configuration.GetSection(DocumentIntelligenceOptions.SectionName));
builder.Services.AddSingleton<DocumentIntelligenceOptionsValidator>();
builder.Services.AddSingleton<DocumentIntelligenceConfigurationState>();
builder.Services.AddHostedService<DocumentIntelligenceStartupValidator>();
builder.Services.AddHttpClient<IDocumentIntelligenceOllamaClient, DocumentIntelligenceOllamaClient>((provider, client) =>
{
    var state = provider.GetRequiredService<DocumentIntelligenceConfigurationState>();
    if (Uri.TryCreate(state.Options.Worker.BaseUrl, UriKind.Absolute, out var uri))
        client.BaseAddress = uri;
    client.Timeout = TimeSpan.FromSeconds(
        Math.Max(1, state.Options.Worker.HealthTimeoutSeconds));
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
builder.Services.AddHttpClient<HIMS.Services.AIAssistant.IAiChatModel, HIMS.API.Utility.AiChatModel>(client =>
{
    var uri = new Uri(builder.Configuration["AiChat:OllamaUrl"] ?? "http://127.0.0.1:11434/");
    if (uri.Scheme is not ("http" or "https") ||
        !DocumentIntelligenceOptionsValidator.IsPrivateOrAllowed(uri.Host, new[] { "localhost" }))
        throw new InvalidOperationException("AI Chat requires a private Ollama endpoint.");
    client.BaseAddress = uri;
    client.Timeout = TimeSpan.FromSeconds(40);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
////Changes by Ashu 28 May 2025
//builder.Services.AddControllers().AddJsonOptions(options =>
//{
//    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
//    options.JsonSerializerOptions.MaxDepth = 64;
//});//

builder.Services.AddEndpointsApiExplorer();
builder.Services.Configure<FormOptions>(o =>
{
    o.ValueLengthLimit = int.MaxValue;
    o.MultipartBodyLengthLimit = long.MaxValue;
    o.MemoryBufferThreshold = int.MaxValue;
});
//Entity Framework  
builder.Services.AddEntityFrameworkSqlServer();
builder.Services.AddDbContextPool<HIMSDbContext>((provider, options) =>
{
    options.UseSqlServer(AppSettings.Settings.CONNECTION_STRING);
    //options.UseSqlServer(EncryptionUtility.DecryptText(AppSettings.Settings.CONNECTION_STRING, SecurityKeys.EnDeKey));
    options.UseInternalServiceProvider(provider);
});
ConnectionStrings.SetConnectionString(AppSettings.Settings.CONNECTION_STRING);
//ConnectionStrings.SetConnectionString(EncryptionUtility.DecryptText(AppSettings.Settings.CONNECTION_STRING, SecurityKeys.EnDeKey));
CommonExtensions.PreloadDinkToPdfDll();

// Bind ABDM settings
//builder.Services.Configure<ABDMSettings>(builder.Configuration.GetSection("ABDMSettings"));
HIMS.ABHA.Configuration.AppSettings.Initialize(builder.Configuration.GetSection("ABDMSettings"));

//var abdmSettings = builder.Configuration
//    .GetSection("ABDMSettings")
//    .Get<ABDMSettings>() ?? new ABDMSettings();

// Retry policy
//var retryPolicy = HttpPolicyExtensions
//    .HandleTransientHttpError()
//    .WaitAndRetryAsync(HIMS.ABHA.Configuration.AppSettings.Current.RetryCount, attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)));

//builder.Services.AddHttpClient<AbdmHttpClient>(c =>
//{
//    c.Timeout = TimeSpan.FromSeconds(HIMS.ABHA.Configuration.AppSettings.Current.RequestTimeoutSeconds);
//}).AddPolicyHandler(retryPolicy);
//// Typed HttpClients
//builder.Services.AddHttpClient<IAbdmTokenService, AbdmTokenService>(c =>
//{
//    c.Timeout = TimeSpan.FromSeconds(HIMS.ABHA.Configuration.AppSettings.Current.RequestTimeoutSeconds);
//}).AddPolicyHandler(retryPolicy);

builder.Services.AddAbhaServices(HIMS.ABHA.Configuration.AppSettings.Current.RequestTimeoutSeconds);
DependencyRegistrar.Register(builder.Services);

using (var serviceProvider = builder.Services.BuildServiceProvider())
using (var scope = serviceProvider.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<HIMSDbContext>();
    try
    {
        if (builder.Environment.IsDevelopment())
        {
            string loginV2Migration = Path.Combine(builder.Environment.ContentRootPath,
                "DbData", "HIMS_Secure_Login_V2.sql");
            if (!File.Exists(loginV2Migration))
                throw new FileNotFoundException("Development login V2 migration was not found.", loginV2Migration);
            db.Database.ExecuteSqlRaw(File.ReadAllText(loginV2Migration));
        }

        var offsetMinutes = db.AppSettings.FirstOrDefault(x => x.SettingKey == "TimeOffsetMinutes")?.SettingValue.ToInt() ?? 0;
        string CurrencySymbol = db.MSystemConfigs.FirstOrDefault(x => x.SystemName == "CurrencySymbol")?.SystemInputValue ?? "$";
        CurrencyHelper.Configure(CurrencySymbol);

        AppTime.Configure(offsetMinutes);
    }
    catch (Microsoft.Data.SqlClient.SqlException ex) when (builder.Environment.IsDevelopment())
    {
        scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("Startup")
            .LogWarning(ex,
                "The development database is temporarily unavailable. Starting with fallback runtime defaults; requests will retry when SQL becomes reachable.");
        CurrencyHelper.Configure("$");
        AppTime.Configure(0);
    }
}
builder.Services.AddMvc(opt =>
{
    opt.EnableEndpointRouting = false;
    opt.Filters.Add(typeof(ValidateModelStateAttribute));
    opt.Filters.Add(typeof(RequestScopeActionFilter));
}).AddFluentValidation(fvc => fvc.RegisterValidatorsFromAssemblyContaining<Program>());

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

builder.Services.Configure<IISServerOptions>(options =>
{
    options.AllowSynchronousIO = true;
});

MapperConfiguration mapperConfiguration = new(configure => configure.AddProfile<ApplicationMappingProfile>(), NullLoggerFactory.Instance);
mapperConfiguration.CreateMapper().InitializeMapper();

builder.Services.AddMvc().AddJsonOptions(jsonOptions =>
{
    jsonOptions.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    jsonOptions.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    jsonOptions.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    // jsonOptions.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
});

builder.Services.AddApiVersioning(config =>
{
    config.DefaultApiVersion = new ApiVersion(1, 0);
    config.AssumeDefaultVersionWhenUnspecified = true;
    config.ReportApiVersions = true;
    config.ApiVersionReader = new HeaderApiVersionReader("api-version");
});

var loginKeyProvider = new LoginV2KeyProvider(builder.Configuration,
    allowEphemeralDevelopmentKey: builder.Environment.IsDevelopment() ||
        builder.Configuration.GetValue<bool>("LoginV2:AllowEphemeralKey"));
if (!loginKeyProvider.IsConfigured)
    throw new InvalidOperationException(loginKeyProvider.ConfigurationError ?? "JWT/V2 RSA key provider is not configured.");
string jwtIssuer = AppSettings.Settings.AuthenticationSettings.Issuer ?? string.Empty;
string jwtAudience = AppSettings.Settings.AuthenticationSettings.Audience ?? string.Empty;
if (string.IsNullOrWhiteSpace(jwtIssuer) || string.IsNullOrWhiteSpace(jwtAudience))
    throw new InvalidOperationException("AuthenticationSettings Issuer and Audience must be configured.");
builder.Services.AddAuthentication(auth =>
{
    auth.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    auth.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = builder.Environment.IsProduction();
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKeys = loginKeyProvider.All.Select(key => new RsaSecurityKey(key.Rsa.ExportParameters(false))
        {
            KeyId = key.Kid
        }),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        RequireExpirationTime = true,
        RequireSignedTokens = true,
        ValidAlgorithms = new[] { SecurityAlgorithms.RsaSha256 },
        ClockSkew = TimeSpan.FromMinutes(1)
    };
});
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});
builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
builder.Services.AddSingleton<ILoginV2KeyProvider>(loginKeyProvider);
builder.Services.AddScoped<ILoginV2Store, DbLoginV2Store>();
builder.Services.AddSingleton<LoginRateLimiter>();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "API.Project", Version = "v1" });
    c.MapType<DateTime>(() => new OpenApiSchema { Format = "dd/MMM/yyyy hh:mm tt", Type = "DateTime" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "JWT Authorization header using the Bearer scheme.",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter your token in the text input below.\r\n\r\nExample: \"12345abcdef\"",
    });
    c.CustomSchemaIds(type => type.FullName!.Replace("+", "."));
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                          new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                                }
                            },
                            Array.Empty<string>()

                    }
                });
});
string[] CorsAllowUrls = AppSettings.Settings.CorsAllowUrls.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(url => url.Trim()).ToArray();
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "CorsPolicy",
        policy =>
        {
            policy.SetIsOriginAllowed(origin =>
            {
                try
                {
                    var uri = new Uri(origin);
                    bool allowPrivateOrigins = builder.Environment.IsDevelopment() &&
                        builder.Configuration.GetValue("LoginSecurity:AllowPrivateNetworkOrigins", true);
                    if (LocalNetworkPolicy.IsLoopbackOrPrivateHost(uri.Host) && allowPrivateOrigins)
                        return true;
                    return CorsAllowUrls.Contains(origin);
                }
                catch
                {
                    return false;
                }
            })
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials()
            .WithExposedHeaders("Content-Disposition");
        });
});


var app = builder.Build();
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseStaticFiles();
app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint(AppSettings.Settings.SwaggerUrl, "API v1"));

app.UseMiddleware<LoginRateLimitMiddleware>();
app.UseCors("CorsPolicy");
//app.UseWebSockets();
app.MapHub<NotificationHub>("/himshub").AllowAnonymous();
app.MapHub<DocumentProcessingHub>("/document-processing-hub");
// register exception, request-context and audit middleware before routing/endpoints
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseRouting();
app.UseAuthentication();
app.UseMiddleware<RequestContextMiddleware>();
app.UseMiddleware<RequestAuditMiddleware>();
app.UseAuthorization();
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});
using (var scope = app.Services.CreateScope())
{
    var pdfService = scope.ServiceProvider.GetRequiredService<DinkToPdfService>();
    CommonExtensions.Initialize(pdfService);
}



app.Run();
