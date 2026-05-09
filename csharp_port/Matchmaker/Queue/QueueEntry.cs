namespace Matchmaker.Queue;

using Matchmaker.Domain;

public readonly record struct QueueEntry(double Priority, int DivisionId, Division Division);
