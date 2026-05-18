namespace DentalClinic.Infrastructure.Options;

/// <summary>
/// SMTP configuration loaded from appsettings.json under the "EmailSettings" key.
/// </summary>
public sealed class EmailSettings
{
    public const string SectionName = "EmailSettings";

    /// <summary>SMTP server hostname (e.g. smtp.gmail.com).</summary>
    public string Host { get; set; } = string.Empty;

    /// <summary>SMTP server port (587 for TLS, 465 for SSL, 25 for plain).</summary>
    public int Port { get; set; } = 587;

    /// <summary>Whether to use SSL/TLS on connection.</summary>
    public bool UseSsl { get; set; } = false;

    /// <summary>SMTP authentication username.</summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>SMTP authentication password or app-specific password.</summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>Address that appears in the "From" field.</summary>
    public string FromAddress { get; set; } = string.Empty;

    /// <summary>Display name that appears alongside the From address.</summary>
    public string FromName { get; set; } = "Clínica Dental";
}
