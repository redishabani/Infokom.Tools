using System.Xml;

namespace Infokom.SVG.NET.Elements
{
	public abstract class SvgPolyElement : SvgElement
	{
		public string Points { get; set; } = string.Empty;

		protected override void WriteAttributes(XmlElement element) =>  Set(element, "points", this.Points);
	}
}
