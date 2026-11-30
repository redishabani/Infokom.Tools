using Infokom.Tools.Domain.Atomics;

namespace Infokom.Tools.Domain.Records
{
	public sealed record GuidGenerationOptions(
	    GuidVersion Version,
	    GuidNamespacePreset NamespacePreset = GuidNamespacePreset.Dns,
	    Guid? CustomNamespace = null,
	    GuidName? Name = null);
}
