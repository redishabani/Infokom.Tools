using Infokom.SVG.NET.Atomics;

using System.Xml;

namespace Infokom.SVG.NET.Elements
{
	public sealed class SvgImage : SvgElement
	{
		public override string ElementName => "image";

		public SvgLength X { get; set; }
		public SvgLength Y { get; set; }
		public SvgLength Width { get; set; }
		public SvgLength Height { get; set; }
		public string Href { get; set; }
		public string PreserveAspectRatio { get; set; }

		protected override void WriteAttributes(XmlElement element)
		{
			Set(element, "x", this.X);
			Set(element, "y", this.Y);
			Set(element, "width", this.Width);
			Set(element, "height", this.Height);
			Set(element, "href", this.Href);
			Set(element, "preserveAspectRatio", this.PreserveAspectRatio);
		}
	}
}
