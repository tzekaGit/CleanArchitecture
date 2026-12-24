namespace CleanArchitecture.Application.Common.Exceptions;

public class ConflictException(string message, object? current = null) : Exception(message)
{
    /// <summary>The state stored now, so the client can merge it with its own edits.</summary>
    public object? Current { get; } = current;
}

