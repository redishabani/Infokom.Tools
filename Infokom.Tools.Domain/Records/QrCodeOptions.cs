using Infokom.Tools.Domain.Atomics;

namespace Infokom.Tools.Domain.Records
{
	public sealed record QrCodeOptions
	{
	    public required string Text { get; init; }
	    public int PixelsPerModule { get; init; } = 6;
	    public QrErrorCorrectionLevel ErrorCorrection { get; init; } = QrErrorCorrectionLevel.Quartile;
	    public QrCodeFormat Format { get; init; } = QrCodeFormat.Png;
	    public HexColor Foreground { get; init; } = HexColor.Black;
	    public HexColor Background { get; init; } = HexColor.White;
	    public bool DrawQuietZones { get; init; } = true;
	}
}
