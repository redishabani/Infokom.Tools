namespace Infokom.Tools.Domain.Records
{
	public sealed record DateTimeConversionResult(
	    DateTimeOffset Utc,
	    DateTimeOffset Local,
	    long UnixSeconds,
	    long UnixMilliseconds);
}
