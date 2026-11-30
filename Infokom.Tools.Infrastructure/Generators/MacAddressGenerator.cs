using System.Security.Cryptography;
using Infokom.Tools.Application.Generators;
using Infokom.Tools.Domain.Atomics;
using Infokom.Tools.Domain.Records;

namespace Infokom.Tools.Infrastructure.Generators
{
	public sealed class MacAddressGenerator : IMacAddressGenerator
	{
	    public MacAddress Generate(MacAddressOptions options)
	    {
		   ArgumentNullException.ThrowIfNull(options);
		   if (!Enum.IsDefined(options.Format) || !Enum.IsDefined(options.Type))
		   {
			  throw new ArgumentOutOfRangeException(nameof(options), "Select a supported MAC address type and format.");
		   }

		   Span<byte> octets = stackalloc byte[6];
		   RandomNumberGenerator.Fill(octets);
		   octets[0] = (byte)((octets[0] & 0xFC) |
			  (options.LocallyAdministered ? 0x02 : 0x00) |
			  (options.Type == MacAddressType.Multicast ? 0x01 : 0x00));

		   return new MacAddress(octets[0], octets[1], octets[2], octets[3], octets[4], octets[5], options.Format, options.Type, options.LocallyAdministered);
	    }
	}
}
