namespace CleanArchitecture.Domain.Common;

/// <summary>
/// Base interface for all domain events
/// Domain events represent something that happened in the domain
/// </summary>
public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}
