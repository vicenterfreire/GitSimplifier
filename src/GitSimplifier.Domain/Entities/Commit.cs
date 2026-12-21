namespace GitSimplifier.Domain.Entities;

public sealed record Commit(
    string Sha,
    string ShortSha,
    string Author,
    DateTimeOffset CommittedAt,
    string Subject);
