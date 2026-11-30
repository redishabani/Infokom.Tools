using Infokom.SVG.NET.Atomics;

using System.Xml;

namespace Infokom.SVG.NET.Elements
{
	public sealed class SvgEllipse : SvgElement
	{
		public override string ElementName => "ellipse";

		public SvgLength Cx { get; set; }
		public SvgLength Cy { get; set; }
		public SvgLength Rx { get; set; }
		public SvgLength Ry { get; set; }

		protected override void WriteAttributes(XmlElement element)
		{
			Set(element, "cx", this.Cx);
			Set(element, "cy", this.Cy);
			Set(element, "rx", this.Rx);
			Set(element, "ry", this.Ry);
		}
	}
}
