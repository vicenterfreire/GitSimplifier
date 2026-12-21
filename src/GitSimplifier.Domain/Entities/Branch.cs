namespace GitSimplifier.Domain.Entities;

public sealed record Branch(string Name, string ShortSha, bool IsCurrent);
