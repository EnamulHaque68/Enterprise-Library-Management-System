namespace LMS.BuildingBlocks.Contracts.Auth;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "LMS.EnterprisePlatform";
    public string Audience { get; set; } = "LMS.EnterprisePlatform.Client";
    public string SigningKey { get; set; } = "Enterprise_LMS_Master_Secret_Key_At_Least_32_Bytes_Long_2026_Secure!";
    public int AccessTokenExpirationMinutes { get; set; } = 30;
    public int RefreshTokenExpirationDays { get; set; } = 7;
}

public class LockoutOptions
{
    public const string SectionName = "Security:Lockout";

    public int MaxFailedAccessAttempts { get; set; } = 5;
    public int DefaultLockoutTimeSpanMinutes { get; set; } = 15;
}

public class PasswordPolicyOptions
{
    public const string SectionName = "Security:PasswordPolicy";

    public int RequiredLength { get; set; } = 8;
    public bool RequireDigit { get; set; } = true;
    public bool RequireLowercase { get; set; } = true;
    public bool RequireUppercase { get; set; } = true;
    public bool RequireNonAlphanumeric { get; set; } = true;
}
