using System.Security;
using System.Text.RegularExpressions;
using HIMS.Core.Domain.Common;
using HIMS.Data.Models;

namespace HIMS.API.Utility
{
    public static class DocumentStorageHelper
    {
        private static readonly Regex SafeExtension =
            new(@"^\.[A-Za-z0-9]{1,10}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf", ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp", ".tif", ".tiff",
            ".doc", ".docx", ".xls", ".xlsx", ".csv", ".txt"
        };
        public const int MaxFiles = 20;
        public const long MaxFileSize = 20L * 1024 * 1024;

        public static string GetDocumentStorageRoot()
        {
            var configuredPath = AppSettings.Settings?.DocumentStorageBasePath;
            if (string.IsNullOrWhiteSpace(configuredPath))
                throw new InvalidOperationException("DocumentStorageBasePath is not configured.");

            return Path.TrimEndingDirectorySeparator(Path.GetFullPath(configuredPath));
        }

        public static string SanitizeIdentifier(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{fieldName} is required.", fieldName);

            value = value.Trim();
            if (value.Length > 120 ||
                value is "." or ".." ||
                value.IndexOfAny(new[] { '/', '\\', Path.AltDirectorySeparatorChar }) >= 0 ||
                value.Any(char.IsControl) ||
                value.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                throw new ArgumentException($"{fieldName} contains unsafe characters.", fieldName);

            if (value.EndsWith('.') || value.Contains("..", StringComparison.Ordinal))
                throw new ArgumentException($"{fieldName} contains unsafe characters.", fieldName);

            return value;
        }

        public static string ValidateReferenceValue(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{fieldName} is required.", fieldName);

            value = value.Trim();
            if (value.Length > 120 ||
                value is "." or ".." ||
                value.Any(char.IsControl) ||
                value.Contains("..", StringComparison.Ordinal))
                throw new ArgumentException($"{fieldName} contains unsafe characters.", fieldName);

            return value;
        }

        public static string SanitizePathSegment(string value, string fieldName)
        {
            var reference = ValidateReferenceValue(value, fieldName);
            var windowsUnsafe = new HashSet<char> { '<', '>', ':', '"', '/', '\\', '|', '?', '*' };
            var sanitized = string.Concat(reference.Select(character =>
                windowsUnsafe.Contains(character) ||
                Path.GetInvalidFileNameChars().Contains(character)
                    ? '_'
                    : character));
            sanitized = sanitized.Replace("..", "__", StringComparison.Ordinal).TrimEnd(' ', '.');
            if (string.IsNullOrWhiteSpace(sanitized) || sanitized is "." or "..")
                throw new ArgumentException($"{fieldName} contains unsafe characters.", fieldName);
            return sanitized;
        }

        public static string CreatePatientFolder(
            string basePath,
            long patientId,
            string registrationNo,
            string visitNo)
        {
            if (patientId <= 0)
                throw new ArgumentException("PatientId is required.", nameof(patientId));

            var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(basePath));
            var folder = Path.GetFullPath(Path.Combine(
                root,
                patientId.ToString(System.Globalization.CultureInfo.InvariantCulture),
                SanitizePathSegment(registrationNo, nameof(registrationNo)),
                SanitizePathSegment(visitNo, nameof(visitNo)),
                "Files"));

            EnsurePathIsWithinRoot(folder, root);
            Directory.CreateDirectory(folder);
            return folder;
        }

        public static async Task<StoredDocument> SaveUniqueFileAsync(
            IFormFile file,
            string folder,
            DateTime uploadDateTime,
            string documentType,
            string referenceNo,
            CancellationToken cancellationToken = default)
        {
            ValidateFile(file);
            var extension = ValidateExtension(Path.GetExtension(file.FileName));
            var safeDocumentType = SanitizeFileNamePart(documentType, "DocumentType");
            var safeReferenceNo = SanitizeFileNamePart(referenceNo, "ReferenceNo");
            var absoluteFolder = Path.GetFullPath(folder);
            Directory.CreateDirectory(absoluteFolder);

            for (var sequence = 1; sequence <= 100000; sequence++)
            {
                var storedFileName =
                    $"{uploadDateTime:yyyy_MM_dd}_{sequence:D4}_{safeDocumentType}_{safeReferenceNo}{extension}";
                if (storedFileName.Length > 250)
                    throw new ArgumentException("The generated document file name is too long.");
                var physicalPath = Path.Combine(absoluteFolder, storedFileName);
                FileStream destination;

                try
                {
                    destination = new FileStream(
                        physicalPath,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.None,
                        81920,
                        FileOptions.Asynchronous | FileOptions.SequentialScan | FileOptions.WriteThrough);
                }
                catch (IOException) when (File.Exists(physicalPath))
                {
                    continue;
                }

                try
                {
                    await using (destination)
                    {
                        await using var source = file.OpenReadStream();
                        await source.CopyToAsync(destination, cancellationToken);
                        await destination.FlushAsync(cancellationToken);
                    }

                    return new StoredDocument(storedFileName, physicalPath, extension, file.Length);
                }
                catch (Exception writeException)
                {
                    try
                    {
                        if (File.Exists(physicalPath))
                            File.Delete(physicalPath);
                    }
                    catch (Exception cleanupException)
                    {
                        throw new AggregateException(
                            "The document write failed and its partial file could not be removed.",
                            new[] { writeException, cleanupException });
                    }
                    throw;
                }
            }

            throw new IOException("A unique document file name could not be allocated.");
        }

        public static void ValidateFile(IFormFile? file)
        {
            if (file == null)
                throw new ArgumentException("Document is required.", nameof(file));
            if (file.Length <= 0)
                throw new ArgumentException("Document cannot be empty.", nameof(file));
            if (file.Length > MaxFileSize)
                throw new ArgumentException("Document exceeds the 20 MiB limit.", nameof(file));

            ValidateOriginalFileName(file.FileName);
            if (!AllowedExtensions.Contains(Path.GetExtension(file.FileName)))
                throw new ArgumentException("Document file type is not supported.", nameof(file));
        }

        public static string ValidateOriginalFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("OriginalFileName is required.", nameof(fileName));
            if (fileName.Length > 250 ||
                fileName.IndexOfAny(new[] { '/', '\\' }) >= 0 ||
                fileName.Any(char.IsControl) ||
                fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
                fileName is "." or "..")
                throw new ArgumentException("OriginalFileName contains unsafe characters.", nameof(fileName));

            ValidateExtension(Path.GetExtension(fileName));
            return fileName.Trim();
        }

        public static string GetRenamedFileName(string? name, string original)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required.");
            name = name.Trim();
            var originalExtension = ValidateExtension(Path.GetExtension(original));
            var newExtension = Path.GetExtension(name);
            if (string.IsNullOrEmpty(newExtension))
                name += originalExtension;
            else if (!string.Equals(newExtension, originalExtension, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("The original file extension must be preserved.");
            if (string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(name)))
                throw new ArgumentException("Name is required.");
            return ValidateOriginalFileName(name);
        }

        public static string ValidateExtension(string extension)
        {
            if (string.IsNullOrWhiteSpace(extension) || !SafeExtension.IsMatch(extension))
                throw new ArgumentException("The document must have a safe file extension.", nameof(extension));

            return extension.ToLowerInvariant();
        }

        public static string SanitizeFileNamePart(string value, string fieldName)
        {
            value = SanitizePathSegment(value, fieldName);
            return string.Concat(value.Select(character =>
                char.IsLetterOrDigit(character) || character is '-' or '.' ? character : '_'));
        }

        public static string ResolveStoredPath(DocumentFile file, string legacyRoot)
        {
            if (!string.IsNullOrWhiteSpace(file.PhysicalStoragePath))
            {
                var path = Path.GetFullPath(file.PhysicalStoragePath);
                EnsurePathIsWithinRoot(path, GetDocumentStorageRoot());
                if (!File.Exists(path))
                    throw new FileNotFoundException("The stored document was not found.", path);
                return path;
            }

            var safeName = ValidateStoredFileName(file.SavedFileName);
            var root = Path.GetFullPath(legacyRoot);
            var pathFromLegacyRoot = Path.GetFullPath(Path.Combine(root, safeName));
            EnsurePathIsWithinRoot(pathFromLegacyRoot, root);
            if (!File.Exists(pathFromLegacyRoot))
                throw new FileNotFoundException("The stored document was not found.", pathFromLegacyRoot);
            return pathFromLegacyRoot;
        }

        public static void DeleteStoredFile(string physicalPath)
        {
            if (string.IsNullOrWhiteSpace(physicalPath))
                return;

            var path = Path.GetFullPath(physicalPath);
            EnsurePathIsWithinRoot(path, GetDocumentStorageRoot());
            if (File.Exists(path))
                File.Delete(path);
        }

        private static string ValidateStoredFileName(string fileName)
        {
            ValidateOriginalFileName(fileName);
            return fileName;
        }

        private static void EnsurePathIsWithinRoot(string path, string root)
        {
            var fullPath = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
            var fullRoot = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
            var rootWithSeparator = fullRoot + Path.DirectorySeparatorChar;
            if (!fullPath.StartsWith(rootWithSeparator, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(fullPath, fullRoot, StringComparison.OrdinalIgnoreCase))
                throw new SecurityException("The document path is outside the configured storage root.");
        }

    }

    public sealed record StoredDocument(
        string StoredFileName,
        string PhysicalPath,
        string Extension,
        long FileSize);
}
