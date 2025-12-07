using Microsoft.Extensions.Options;

namespace LoginTemplate.Misc;

public class AuthenticationConfigurationOptions
{
    public bool RegistrationEnabled { get; set; } = true;
    public bool VerificationEnabled { get; set; } = true;
    public bool UsernameOnlyLogin { get; set; } = false;
}

public class AuthenticationConfiguration
{
    private readonly AuthenticationConfigurationOptions _options;
    
    public AuthenticationConfiguration(IOptions<AuthenticationConfigurationOptions> options)
    {
        _options = options.Value;
    }
    
    public AuthenticationConfigurationOptions GetOptions() => _options;
}