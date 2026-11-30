using Infokom.Tools.Domain.Atomics;

namespace Infokom.Tools.Domain.Records
{
	public sealed record NumberBaseConversionRequest(NumberBaseValue Source, NumberBase TargetBase);
}
