using Infokom.Tools.Domain.Atomics;

namespace Infokom.Tools.Domain.Records
{
	public sealed record GeneratedAsset(QrCodeFormat Format, byte[] Content)
	{
	    public string FileName => $"qr-code.{this.Format.ToString().ToLowerInvariant()}";
	    public string ContentType => this.Format switch
	    {
		   QrCodeFormat.Png => "image/png",
		   QrCodeFormat.Svg => "image/svg+xml",
		   _ => throw new ArgumentOutOfRangeException(nameof(this.Format), this.Format, "Unsupported QR image format.")
	    };
	}
}
