using Infokom.SVG.NET.Atomics;

using System.Xml;

namespace Infokom.SVG.NET.Elements
{
	public sealed class SvgLine : SvgElement
	{
		public override string ElementName => "line";

		public SvgLength X1 { get; set; }
		public SvgLength Y1 { get; set; }
		public SvgLength X2 { get; set; }
		public SvgLength Y2 { get; set; }

		protected override void WriteAttributes(XmlElement element)
		{
			Set(element, "x1", this.X1);
			Set(element, "y1", this.Y1);
			Set(element, "x2", this.X2);
			Set(element, "y2", this.Y2);
		}
	}
}
