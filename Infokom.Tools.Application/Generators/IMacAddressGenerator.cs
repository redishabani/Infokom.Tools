using Infokom.Tools.Domain.Atomics;
using Infokom.Tools.Domain.Records;

namespace Infokom.Tools.Application.Generators
{
	public interface IMacAddressGenerator
	{
	    MacAddress Generate(MacAddressOptions options);
	}
}
