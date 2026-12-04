namespace ProjectWorkPizzeria.Core.Common;

public interface IDateTime
{
    DateTime Now { get; }
    DateTimeOffset OffsetNow { get; }
}
