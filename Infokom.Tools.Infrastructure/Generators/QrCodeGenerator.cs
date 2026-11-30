using System.Text;
using Infokom.Tools.Application.Generators;
using Infokom.Tools.Domain.Atomics;
using Infokom.Tools.Domain.Records;
using QRCoder;

namespace Infokom.Tools.Infrastructure.Generators
{
	public sealed class QrCodeGenerator : IQrCodeGenerator
	{
	    public GeneratedAsset Generate(QrCodeOptions options)
	    {
		   ArgumentNullException.ThrowIfNull(options);
		   ArgumentException.ThrowIfNullOrWhiteSpace(options.Text);
		   if (options.PixelsPerModule is < 1 or > 40)
		   {
			  throw new ArgumentOutOfRangeException(nameof(options), "Pixels per module must be between 1 and 40.");
		   }

		   if (!Enum.IsDefined(options.ErrorCorrection) || !Enum.IsDefined(options.Format))
		   {
			  throw new ArgumentOutOfRangeException(nameof(options), "Select a supported QR code error-correction level and image format.");
		   }

		   using var generator = new QRCodeGenerator();
		   using var data = generator.CreateQrCode(options.Text, ToLibraryLevel(options.ErrorCorrection));
		   var content = options.Format switch
		   {
			  QrCodeFormat.Png => new PngByteQRCode(data).GetGraphic(
				 options.PixelsPerModule,
				 ToRgba(options.Foreground),
				 ToRgba(options.Background),
				 options.DrawQuietZones),
			  QrCodeFormat.Svg => Encoding.UTF8.GetBytes(new SvgQRCode(data).GetGraphic(
				 options.PixelsPerModule,
				 options.Foreground.ToString(),
				 options.Background.ToString(),
				 options.DrawQuietZones)),
			  _ => throw new ArgumentOutOfRangeException(nameof(options), "Unsupported QR image format.")
		   };

		   return new GeneratedAsset(options.Format, content);
	    }

	    private static QRCodeGenerator.ECCLevel ToLibraryLevel(QrErrorCorrectionLevel level) => level switch
	    {
		   QrErrorCorrectionLevel.Low => QRCodeGenerator.ECCLevel.L,
		   QrErrorCorrectionLevel.Medium => QRCodeGenerator.ECCLevel.M,
		   QrErrorCorrectionLevel.Quartile => QRCodeGenerator.ECCLevel.Q,
		   QrErrorCorrectionLevel.High => QRCodeGenerator.ECCLevel.H,
		   _ => throw new ArgumentOutOfRangeException(nameof(level))
	    };

	    private static byte[] ToRgba(HexColor color) => [color.Red, color.Green, color.Blue, byte.MaxValue];
	}
}
