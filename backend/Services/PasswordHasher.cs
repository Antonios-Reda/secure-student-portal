namespace SecureStudentPortal.Api.Services;

/// <summary>
/// Passwords are HASHED with bcrypt (never encrypted, never stored in clear text).
///
/// Why a hash and not AES?
///   Encryption is reversible - whoever holds the key can read every password.
///   A hash is one-way and deliberately slow, so a stolen database cannot be
///   turned back into passwords quickly.
///
/// Work factor 12 means 2^12 rounds: slow enough to make guessing expensive,
/// fast enough to keep a normal login under ~0.3 s.
/// </summary>
public class PasswordHasher
{
    private const int WorkFactor = 12;

    public string Hash(string password) =>
        BCrypt.Net.BCrypt.HashPassword(password, workFactor: WorkFactor);

    public bool Verify(string password, string storedHash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(password, storedHash);
        }
        catch (Exception)
        {
            // A malformed hash in the database must never crash the login endpoint.
            return false;
        }
    }
}
