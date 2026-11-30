using Infokom.Tools.Domain.Records;

namespace Infokom.Tools.Application.Generators
{
	public interface IQrCodeGenerator
	{
	    GeneratedAsset Generate(QrCodeOptions options);
	}
}
