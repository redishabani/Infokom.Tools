using Infokom.SVG.NET.Atomics;
using Infokom.SVG.NET.Elements;

namespace Infokom.SVG.NET.Benchmarks
{
	internal static class Program
	{
		public static void Main()
		{
			SvgDocument document = new(width: new SvgLength(800), height: new SvgLength(600));
			SvgGroup group = new() { Id = "main" };
			SvgGroup innerGroup = new() { Id = "shapes" };
			group.Add(innerGroup);
			document.Add(group);
			document.Save("output.svg");
		}
	}
}
