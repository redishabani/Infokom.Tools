using Infokom.Tools.Domain.Atomics;

namespace Infokom.Tools.Domain.Records
{
	public sealed record MacAddressOptions(
	    MacAddressFormat Format = MacAddressFormat.ColonSeparated,
	    MacAddressType Type = MacAddressType.Unicast,
	    bool LocallyAdministered = true);
}
