using Infokom.Tools.Domain.Records;

namespace Infokom.Tools.Application.Generators
{
	public interface IGuidGenerator
	{
	    GuidGenerationResult Generate(GuidGenerationOptions options);
	}
}
