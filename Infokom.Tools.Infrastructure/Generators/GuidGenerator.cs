using System.Security.Cryptography;
using System.Text;
using Infokom.Tools.Application.Generators;
using Infokom.Tools.Domain.Atomics;
using Infokom.Tools.Domain.Records;

namespace Infokom.Tools.Infrastructure.Generators
{
	public sealed class GuidGenerator : IGuidGenerator
	{
	    private static readonly DateTimeOffset GregorianEpoch = new(1582, 10, 15, 0, 0, 0, TimeSpan.Zero);

	    public GuidGenerationResult Generate(GuidGenerationOptions options)
	    {
		   ArgumentNullException.ThrowIfNull(options);
		   if (!Enum.IsDefined(options.Version))
		   {
			  throw new ArgumentOutOfRangeException(nameof(options), "Select a supported UUID version.");
		   }

		   var value = options.Version switch
		   {
			  GuidVersion.Version1 => CreateVersion1(),
			  GuidVersion.Version3 => CreateNameBased(options, HashAlgorithmName.MD5),
			  GuidVersion.Version4 => Guid.NewGuid(),
			  GuidVersion.Version5 => CreateNameBased(options, HashAlgorithmName.SHA1),
			  GuidVersion.Version7 => Guid.CreateVersion7(),
			  _ => throw new ArgumentOutOfRangeException(nameof(options), "Unsupported UUID version.")
		   };

		   return new GuidGenerationResult(value, options.Version);
	    }

	    private static Guid CreateVersion1()
	    {
		   var timestamp = (ulong)(DateTimeOffset.UtcNow.UtcDateTime.Ticks - GregorianEpoch.UtcDateTime.Ticks);
		   var timeLow = (uint)timestamp;
		   var timeMid = (ushort)(timestamp >> 32);
		   var timeHigh = (ushort)(((timestamp >> 48) & 0x0FFF) | 0x1000);
		   var clockSequence = (ushort)(RandomNumberGenerator.GetInt32(1 << 14) | 0x8000);
		   Span<byte> node = stackalloc byte[6];
		   RandomNumberGenerator.Fill(node);
		   node[0] |= 0x01;
		   return Guid.Parse($"{timeLow:x8}-{timeMid:x4}-{timeHigh:x4}-{clockSequence:x4}-{Convert.ToHexString(node).ToLowerInvariant()}");
	    }

	    private static Guid CreateNameBased(GuidGenerationOptions options, HashAlgorithmName algorithm)
	    {
		   if (options.Name is not GuidName name)
		   {
			  throw new ArgumentException("UUID versions 3 and 5 require a name.", nameof(options));
		   }

		   var namespaceId = options.NamespacePreset switch
		   {
			  GuidNamespacePreset.Dns => new Guid("6ba7b810-9dad-11d1-80b4-00c04fd430c8"),
			  GuidNamespacePreset.Url => new Guid("6ba7b811-9dad-11d1-80b4-00c04fd430c8"),
			  GuidNamespacePreset.Oid => new Guid("6ba7b812-9dad-11d1-80b4-00c04fd430c8"),
			  GuidNamespacePreset.X500 => new Guid("6ba7b814-9dad-11d1-80b4-00c04fd430c8"),
			  GuidNamespacePreset.Custom when options.CustomNamespace is Guid customNamespace => customNamespace,
			  GuidNamespacePreset.Custom => throw new ArgumentException("Choose a valid custom namespace UUID.", nameof(options)),
			  _ => throw new ArgumentOutOfRangeException(nameof(options), "Select a supported UUID namespace.")
		   };

		   var namespaceBytes = Convert.FromHexString(namespaceId.ToString("N"));
		   var nameBytes = Encoding.UTF8.GetBytes(name.Value);
		   var input = new byte[namespaceBytes.Length + nameBytes.Length];
		   namespaceBytes.CopyTo(input, 0);
		   nameBytes.CopyTo(input, namespaceBytes.Length);
		   var hash = algorithm == HashAlgorithmName.MD5
			  ? MD5.HashData(input)
			  : SHA1.HashData(input);
		   hash[6] = (byte)((hash[6] & 0x0F) | (options.Version == GuidVersion.Version3 ? 0x30 : 0x50));
		   hash[8] = (byte)((hash[8] & 0x3F) | 0x80);
		   var hexadecimal = Convert.ToHexString(hash.AsSpan(0, 16)).ToLowerInvariant();
		   var formatted = $"{hexadecimal[..8]}-{hexadecimal[8..12]}-{hexadecimal[12..16]}-{hexadecimal[16..20]}-{hexadecimal[20..]}";
		   return Guid.ParseExact(formatted, "D");
	    }
	}
}
