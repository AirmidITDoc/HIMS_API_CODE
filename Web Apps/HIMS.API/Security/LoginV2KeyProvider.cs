using System.Security.Cryptography;

namespace HIMS.API.Security
{
    public sealed class LoginV2Key
    {
        public string Kid { get; init; } = string.Empty;
        public RSA Rsa { get; init; } = null!;
        public string PublicKey => Convert.ToBase64String(Rsa.ExportSubjectPublicKeyInfo());
    }

    public interface ILoginV2KeyProvider
    {
        bool IsConfigured { get; }
        string? ConfigurationError { get; }
        LoginV2Key Current { get; }
        IEnumerable<LoginV2Key> All { get; }
        bool TryGet(string kid, out LoginV2Key key);
    }

    public sealed class LoginV2KeyProvider : ILoginV2KeyProvider, IDisposable
    {
        private readonly Dictionary<string, LoginV2Key> _keys = new(StringComparer.Ordinal);

        public LoginV2KeyProvider(IConfiguration configuration, bool allowEphemeralDevelopmentKey = false)
        {
            try
            {
                var configuredKeys = configuration.GetSection("LoginV2:Keys").GetChildren()
                    .Where(section => !string.IsNullOrWhiteSpace(section["Kid"]))
                    .Select(section => section.Get<LoginV2KeyConfiguration>())
                    .Where(key => key != null)
                    .Cast<LoginV2KeyConfiguration>()
                    .ToArray();
                var envKey = new LoginV2KeyConfiguration
                {
                    Kid = Environment.GetEnvironmentVariable("HIMS_LOGIN_V2_KID") ??
                        configuration["LoginV2:Kid"] ?? string.Empty,
                    PrivateKeyPkcs8Base64 = Environment.GetEnvironmentVariable("HIMS_LOGIN_V2_PRIVATE_KEY_PKCS8_BASE64") ??
                        configuration["LoginV2:PrivateKeyPkcs8Base64"] ?? string.Empty,
                    PrivateKeyPem = Environment.GetEnvironmentVariable("HIMS_LOGIN_V2_PRIVATE_KEY_PEM") ??
                        configuration["LoginV2:PrivateKeyPem"] ?? string.Empty,
                    PrivateKeyPath = Environment.GetEnvironmentVariable("HIMS_LOGIN_V2_PRIVATE_KEY_PATH") ??
                        configuration["LoginV2:PrivateKeyPath"] ?? string.Empty
                };

                IEnumerable<LoginV2KeyConfiguration> sources = configuredKeys;
                if (configuredKeys.Length == 0)
                    sources = new[] { envKey };

                foreach (var source in sources.Where(x => !string.IsNullOrWhiteSpace(x.Kid)))
                {
                    var rsa = RSA.Create();
                    if (!string.IsNullOrWhiteSpace(source.PrivateKeyPkcs8Base64))
                    {
                        byte[] der = Convert.FromBase64String(source.PrivateKeyPkcs8Base64);
                        rsa.ImportPkcs8PrivateKey(der, out _);
                    }
                    else if (!string.IsNullOrWhiteSpace(source.PrivateKeyPem))
                    {
                        rsa.ImportFromPem(source.PrivateKeyPem);
                    }
                    else if (!string.IsNullOrWhiteSpace(source.PrivateKeyPath))
                    {
                        rsa.ImportFromPem(File.ReadAllText(source.PrivateKeyPath));
                    }
                    else
                    {
                        rsa.Dispose();
                        continue;
                    }

                    if (rsa.KeySize < 2048)
                        throw new CryptographicException("Login V2 RSA keys must be at least 2048 bits.");
                    _keys[source.Kid] = new LoginV2Key { Kid = source.Kid, Rsa = rsa };
                }

                Current = _keys.TryGetValue(configuration["LoginV2:CurrentKid"] ?? envKey.Kid, out var current)
                    ? current
                    : _keys.Values.FirstOrDefault()!;
                if (Current == null && allowEphemeralDevelopmentKey)
                {
                    Current = LoadOrCreateDevelopmentKey(configuration);
                    _keys[Current.Kid] = Current;
                }
                IsConfigured = Current != null;
                if (!IsConfigured)
                    ConfigurationError = "Login V2 is not configured. Set HIMS_LOGIN_V2_KID and HIMS_LOGIN_V2_PRIVATE_KEY_PKCS8_BASE64 (or configure LoginV2 key provider inputs).";
            }
            catch (Exception ex)
            {
                if (allowEphemeralDevelopmentKey)
                {
                    Current = LoadOrCreateDevelopmentKey(configuration);
                    _keys[Current.Kid] = Current;
                    IsConfigured = true;
                    ConfigurationError = null;
                }
                else
                {
                    IsConfigured = false;
                    ConfigurationError = "Login V2 key provider configuration is invalid: " + ex.GetType().Name;
                }
            }
        }

        public bool IsConfigured { get; }
        public string? ConfigurationError { get; }
        public LoginV2Key Current { get; } = null!;
        public IEnumerable<LoginV2Key> All => _keys.Values;
        public bool TryGet(string kid, out LoginV2Key key) => _keys.TryGetValue(kid, out key!);

        private static LoginV2Key LoadOrCreateDevelopmentKey(IConfiguration configuration)
        {
            const string developmentKid = "hims-development-persisted";
            string configuredPath = Environment.GetEnvironmentVariable("HIMS_LOGIN_V2_DEVELOPMENT_KEY_PATH") ??
                configuration["LoginV2:DevelopmentKeyPath"] ?? string.Empty;
            string keyPath = !string.IsNullOrWhiteSpace(configuredPath)
                ? Path.GetFullPath(configuredPath)
                : Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "AirmidTech", "HIMS", "login-v2-development.pem");
            Directory.CreateDirectory(Path.GetDirectoryName(keyPath)!);
            var rsa = RSA.Create();
            try
            {
                if (File.Exists(keyPath))
                {
                    rsa.ImportFromPem(File.ReadAllText(keyPath));
                }
                else
                {
                    string base64 = Convert.ToBase64String(rsa.ExportPkcs8PrivateKey());
                    string privatePem = "-----BEGIN PRIVATE KEY-----\n" +
                        string.Join("\n", Enumerable.Range(0, (base64.Length + 63) / 64)
                            .Select(index => base64.Substring(index * 64, Math.Min(64, base64.Length - index * 64)))) +
                        "\n-----END PRIVATE KEY-----\n";
                    try
                    {
                        using FileStream stream = new(keyPath, FileMode.CreateNew, FileAccess.Write,
                            FileShare.None);
                        using var writer = new StreamWriter(stream);
                        writer.Write(privatePem);
                    }
                    catch (IOException) when (File.Exists(keyPath))
                    {
                        rsa.ImportFromPem(File.ReadAllText(keyPath));
                    }
                }
                if (rsa.KeySize < 2048)
                    throw new CryptographicException("The persisted development login key is too small.");
                return new LoginV2Key { Kid = developmentKid, Rsa = rsa };
            }
            catch
            {
                rsa.Dispose();
                throw;
            }
        }

        public void Dispose()
        {
            foreach (var key in _keys.Values)
                key.Rsa.Dispose();
        }
    }

    public sealed class LoginV2KeyConfiguration
    {
        public string Kid { get; set; } = string.Empty;
        public string PrivateKeyPkcs8Base64 { get; set; } = string.Empty;
        public string PrivateKeyPem { get; set; } = string.Empty;
        public string PrivateKeyPath { get; set; } = string.Empty;
    }
}
