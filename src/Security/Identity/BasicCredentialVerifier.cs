namespace CleanArchitecture.Security.Identity;

public sealed record BasicCredential(string UserName, string Password);

public sealed record VerificationResult(bool Succeeded, string? FailureReason = null);

public interface ICredentialVerifier<TCredential>
{
    VerificationResult Verify(TCredential credential);
}

public sealed class BasicCredentialVerifier : ICredentialVerifier<BasicCredential>
{
    public VerificationResult Verify(BasicCredential credential)
    {
        if (string.IsNullOrWhiteSpace(credential.UserName))
            return new VerificationResult(false, "Username missing");

        if (string.IsNullOrWhiteSpace(credential.Password))
            return new VerificationResult(false, "Password missing");

        return new VerificationResult(true);
    }
}

