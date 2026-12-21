using System.Security.Cryptography;

namespace SecureStudentPortal.Api.Services;

/// <summary>
/// Loads the AES-256 key from OUTSIDE the database and OUTSIDE the source code.
///
/// Order of precedence:
///   1. Environment variable  SSP_AES_KEY   (base64 of 32 bytes)  - best for a demo machine
///   2. Key file              Security:EncryptionKeyPath          - default: %APPDATA%\SecureStudentPortal\aes.key
///   3. Generate a new key and save it to that file (first run only)
///
/// The key file must never be committed to git and must never live in the database.
/// </summary>
public class KeyProvider
{
    public const string EnvironmentVariableName = "SSP_AES_KEY";
    private readonly ILogger<KeyProvider> _logger;

    public byte[] Key { get; }
    public string Source { get; }
    public string KeyFilePath { get; }

    public KeyProvider(IConfiguration configuration, IHostEnvironment environment, ILogger<KeyProvider> logger)
    {
        _logger = logger;

        // Where the key file lives (a path outside the project by default).
        var configuredPath = configuration["Security:EncryptionKeyPath"];
        if (string.IsNullOrWhiteSpace(configuredPath))
        {
            configuredPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "SecureStudentPortal",
                "aes.key");
        }
        KeyFilePath = Path.IsPathRooted(configuredPath)
            ? configuredPath
            : Path.Combine(environment.ContentRootPath, configuredPath);

        // 1) Environment variable wins - it is the easiest way to move a key to another machine.
        var fromEnvironment = Environment.GetEnvironmentVariable(EnvironmentVariableName);
        if (!string.IsNullOrWhiteSpace(fromEnvironment))
        {
            Key = Convert.FromBase64String(fromEnvironment.Trim());
            Source = $"environment variable {EnvironmentVariableName}";
            EnsureKeyLength();
            _logger.LogInformation("AES key loaded from the environment variable {Variable}.", EnvironmentVariableName);
            return;
        }

        // 2) Key file on disk.
        if (File.Exists(KeyFilePath))
        {
            Key = Convert.FromBase64String(File.ReadAllText(KeyFilePath).Trim());
            Source = $"key file {KeyFilePath}";
            EnsureKeyLength();
            _logger.LogInformation("AES key loaded from {Path}.", KeyFilePath);
            return;
        }

        // 3) First run: create one and store it outside the project folder.
        Key = RandomNumberGenerator.GetBytes(32);
        Directory.CreateDirectory(Path.GetDirectoryName(KeyFilePath)!);
        File.WriteAllText(KeyFilePath, Convert.ToBase64String(Key));
        Source = $"newly generated key file {KeyFilePath}";
        _logger.LogWarning(
            "No AES key found, so a new one was generated at {Path}. " +
            "Keep this file safe: if it is lost, the encrypted national IDs can no longer be read.",
            KeyFilePath);
    }

    private void EnsureKeyLength()
    {
        if (Key.Length != 32)
            throw new InvalidOperationException("The AES-256 key must be exactly 32 bytes (base64 of 32 bytes).");
    }
}
