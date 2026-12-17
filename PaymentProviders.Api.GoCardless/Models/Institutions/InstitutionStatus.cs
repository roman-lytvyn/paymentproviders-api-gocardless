namespace PaymentProviders.Api.GoCardless.Models;

/// <summary>The status of the institution</summary>
public static class InstitutionStatus
{
    public const string Enabled = "enabled";

    public const string Disabled = "disabled";

    public const string TemporarilyDisabled = "temporarily_disabled";
}
