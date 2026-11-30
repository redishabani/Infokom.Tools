using Infokom.Tools.Domain.Atomics;

namespace Infokom.Tools.Domain.Records
{
	public sealed record GuidGenerationResult(Guid Value, GuidVersion Version);
}
