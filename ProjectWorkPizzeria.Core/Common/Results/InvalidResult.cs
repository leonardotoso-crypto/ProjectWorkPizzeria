namespace ProjectWorkPizzeria.Core.Common.Results;

public record InvalidResult(IDictionary<string, string[]> Failures);
