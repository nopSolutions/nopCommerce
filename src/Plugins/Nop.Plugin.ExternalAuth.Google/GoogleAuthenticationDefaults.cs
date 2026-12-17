namespace Nop.Plugin.ExternalAuth.Google;

/// <summary>
/// Represents plugin constants
/// </summary>
public class GoogleAuthenticationDefaults
{
    /// <summary>
    /// Gets a plugin system name
    /// </summary>
    public static string SystemName => "ExternalAuth.Google";

    /// <summary>
    /// Gets a name of error callback method
    /// </summary>
    public static string ErrorCallback => "ErrorCallback";

    /// <summary>
    /// Gets the path Google redirects to after the user signs in (default of the ASP.NET Core Google handler)
    /// </summary>
    public static string CallbackPath => "signin-google";

    /// <summary>
    /// Gets the claim type that holds Google's "email_verified" flag
    /// </summary>
    public static string EmailVerifiedClaimType => "urn:google:email_verified";
}
