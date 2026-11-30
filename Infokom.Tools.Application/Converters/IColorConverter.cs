using Infokom.Tools.Domain.Atomics;
using Infokom.Tools.Domain.Records;

namespace Infokom.Tools.Application.Converters
{
	public interface IColorConverter
	{
	    ColorConversionResult Convert(HexColor color);
	}
}
